using System.Buffers.Binary;
using System.IO;
using System.Text;
using Isolarium.Migration;

namespace Isolarium.Tests.Migration;

/// <summary>Auslesen von .vbox, .vmx und .ovf (ohne Dateizugriff).</summary>
public class ConfigReaderTests
{
    private const string VboxFolder = @"C:\VMs\TEST-Win";

    // VirtualBox 7: Firmware unter <Platform>, zwei Platten, eine davon als Differenzplatte (Snapshot aktiv).
    private const string VboxEfiWithSnapshot = """
        <?xml version="1.0"?>
        <VirtualBox xmlns="http://www.virtualbox.org/" version="1.19-windows">
          <Machine uuid="{11111111-1111-1111-1111-111111111111}" name="TEST-Win" OSType="Windows11_64"
                   currentSnapshot="{99999999-9999-9999-9999-999999999999}" snapshotFolder="Snapshots">
            <MediaRegistry>
              <HardDisks>
                <HardDisk uuid="{aaaaaaaa-0000-0000-0000-000000000001}" location="TEST-Win.vdi" format="VDI" type="Normal">
                  <HardDisk uuid="{aaaaaaaa-0000-0000-0000-000000000002}" location="Snapshots/{aaaaaaaa-0000-0000-0000-000000000002}.vdi" format="VDI"/>
                </HardDisk>
                <HardDisk uuid="{bbbbbbbb-0000-0000-0000-000000000001}" location="D:/Daten/TEST-Daten.vmdk" format="VMDK" type="Normal"/>
              </HardDisks>
            </MediaRegistry>
            <Snapshot uuid="{99999999-9999-9999-9999-999999999999}" name="Vor Update">
              <Hardware>
                <CPU count="1"/>
                <Memory RAMSize="1024"/>
                <StorageControllers>
                  <StorageController name="SATA" type="AHCI">
                    <AttachedDevice type="HardDisk" port="0" device="0"><Image uuid="{aaaaaaaa-0000-0000-0000-000000000001}"/></AttachedDevice>
                  </StorageController>
                </StorageControllers>
              </Hardware>
            </Snapshot>
            <Hardware>
              <Platform architecture="x86">
                <Firmware type="EFI"/>
              </Platform>
              <CPU count="4"/>
              <Memory RAMSize="8192"/>
              <StorageControllers>
                <StorageController name="SATA" type="AHCI">
                  <AttachedDevice type="HardDisk" port="0" device="0"><Image uuid="{aaaaaaaa-0000-0000-0000-000000000002}"/></AttachedDevice>
                  <AttachedDevice type="DVD" port="1" device="0"/>
                  <AttachedDevice type="HardDisk" port="2" device="0"><Image uuid="{bbbbbbbb-0000-0000-0000-000000000001}"/></AttachedDevice>
                </StorageController>
              </StorageControllers>
            </Hardware>
          </Machine>
        </VirtualBox>
        """;

    [Fact]
    public void Vbox_Efi_RamCpu_MehrerePlatten_Snapshot()
    {
        var info = VirtualBoxConfigReader.Read(Path.Combine(VboxFolder, "TEST-Win.vbox"), VboxEfiWithSnapshot);

        Assert.Equal(ForeignSourceKind.VirtualBox, info.Kind);
        Assert.Equal("TEST-Win", info.Name);
        Assert.Equal(8192, info.MemoryMB);        // aktueller Stand, nicht der Snapshot (1024)
        Assert.Equal(4, info.ProcessorCount);
        Assert.Equal(FirmwareType.Efi, info.Firmware);
        Assert.Equal(2, info.SuggestedGeneration);
        Assert.Equal(GuestOsFamily.Windows, info.GuestOs);

        Assert.Equal(2, info.Disks.Count);
        Assert.Equal(Path.Combine(VboxFolder, "Snapshots", "{aaaaaaaa-0000-0000-0000-000000000002}.vdi"), info.Disks[0].Path);
        Assert.True(info.Disks[0].IsDifferencing);
        Assert.Equal("TEST-Win.vdi", info.Disks[0].ParentHint);
        Assert.Equal(DiskFormat.Vdi, info.Disks[0].Format);
        Assert.Equal(@"D:\Daten\TEST-Daten.vmdk", info.Disks[1].Path);
        Assert.False(info.Disks[1].IsDifferencing);

        Assert.True(info.HasSnapshots);
        Assert.Contains("einen Snapshot", Assert.Single(info.SnapshotHints));
    }

    [Fact]
    public void Vbox_OhneFirmware_IstBios_Linux_EineCpuOhneAngabe()
    {
        const string vbox = """
            <VirtualBox xmlns="http://www.virtualbox.org/">
              <Machine name="TEST-Ubuntu" OSType="Ubuntu_64">
                <MediaRegistry><HardDisks><HardDisk uuid="{c0000000-0000-0000-0000-000000000001}" location="TEST-Ubuntu.vdi" format="VDI"/></HardDisks></MediaRegistry>
                <Hardware>
                  <CPU/>
                  <Memory RAMSize="2048"/>
                </Hardware>
                <StorageControllers>
                  <StorageController name="IDE">
                    <AttachedDevice type="HardDisk" port="0" device="0"><Image uuid="{C0000000-0000-0000-0000-000000000001}"/></AttachedDevice>
                  </StorageController>
                </StorageControllers>
              </Machine>
            </VirtualBox>
            """;

        var info = VirtualBoxConfigReader.Read(@"C:\VMs\TEST-Ubuntu\TEST-Ubuntu.vbox", vbox);

        Assert.Equal(FirmwareType.Bios, info.Firmware);
        Assert.Equal(1, info.SuggestedGeneration);
        Assert.Equal(GuestOsFamily.Linux, info.GuestOs);
        Assert.Equal(1, info.ProcessorCount);
        Assert.Equal(2048, info.MemoryMB);
        Assert.False(info.HasSnapshots);
        Assert.Equal(@"C:\VMs\TEST-Ubuntu\TEST-Ubuntu.vdi", Assert.Single(info.Disks).Path); // UUID-Vergleich ohne Groß-/Kleinschreibung
    }

    [Fact]
    public void Vbox_PlatteNichtImRegister_WirdGemeldet()
    {
        const string vbox = """
            <VirtualBox><Machine name="TEST-Alt"><Hardware><Memory RAMSize="512"/></Hardware>
              <StorageControllers><StorageController name="SATA">
                <AttachedDevice type="HardDisk" port="0" device="0"><Image uuid="{d0000000-0000-0000-0000-000000000001}"/></AttachedDevice>
              </StorageController></StorageControllers>
            </Machine></VirtualBox>
            """;

        var info = VirtualBoxConfigReader.Read(@"C:\VMs\TEST-Alt.vbox", vbox);

        Assert.Empty(info.Disks);
        Assert.Contains("globalen Medienliste", Assert.Single(info.ReadWarnings));
    }

    [Fact]
    public void Vbox_KaputtesXml_VerstaendlicherFehler()
    {
        var ex = Assert.Throws<MigrationException>(() => VirtualBoxConfigReader.Read(@"C:\x\TEST.vbox", "<VirtualBox><Machine"));
        Assert.Contains("beschädigt", ex.Message);
    }

    private const string VmxEfi = """
        .encoding = "windows-1252"
        displayName = "TEST-VMware"
        guestOS = "windows11-64"
        firmware = "efi"
        memsize = "6144"
        numvcpus = "2"
        nvme0.present = "TRUE"
        nvme0:0.fileName = "TEST-VMware.vmdk"
        nvme0:0.present = "TRUE"
        sata0:1.fileName = "E:\ISO\setup.iso"
        sata0:1.deviceType = "cdrom-image"
        scsi0:1.fileName = "TEST-Daten-000002.vmdk"
        scsi0:1.present = "TRUE"
        scsi0:2.fileName = "Alt.vmdk"
        scsi0:2.present = "FALSE"
        """;

    [Fact]
    public void Vmx_Efi_RamCpu_Platten_SnapshotPlatte_OhneCdUndAbgeschaltete()
    {
        var info = VmxConfigReader.Read(@"C:\VMware\TEST-VMware\TEST-VMware.vmx", VmxEfi);

        Assert.Equal(ForeignSourceKind.VMware, info.Kind);
        Assert.Equal("TEST-VMware", info.Name);
        Assert.Equal(6144, info.MemoryMB);
        Assert.Equal(2, info.ProcessorCount);
        Assert.Equal(FirmwareType.Efi, info.Firmware);
        Assert.Equal(GuestOsFamily.Windows, info.GuestOs);
        Assert.Collection(info.Disks,
            d => Assert.Equal(@"C:\VMware\TEST-VMware\TEST-VMware.vmdk", d.Path),
            d =>
            {
                Assert.Equal(@"C:\VMware\TEST-VMware\TEST-Daten-000002.vmdk", d.Path);
                Assert.True(d.IsDifferencing);
            });
        Assert.True(info.HasSnapshots);
    }

    [Fact]
    public void Vmx_OhneFirmware_IstBios_OhneCpuAngabeEine()
    {
        var info = VmxConfigReader.Read(@"C:\VMware\TEST\TEST.vmx", "displayName = \"TEST\"\nguestOS = \"ubuntu-64\"\nmemsize = \"1024\"\nscsi0:0.fileName = \"TEST.vmdk\"\n");

        Assert.Equal(FirmwareType.Bios, info.Firmware);
        Assert.Equal(1, info.ProcessorCount);
        Assert.Equal(GuestOsFamily.Linux, info.GuestOs);
        Assert.False(info.HasSnapshots);
    }

    [Fact]
    public void Vmsd_ZaehltSnapshots()
    {
        Assert.Equal(2, VmxConfigReader.SnapshotCount("snapshot.lastUID = \"2\"\nsnapshot.numSnapshots = \"2\"\n"));
        Assert.Equal(0, VmxConfigReader.SnapshotCount(".encoding = \"UTF-8\"\n"));
    }

    // OVF aus VMware: Firmware über vmw:Config, Speicher in „byte * 2^20“, Kapazität in GB.
    private const string OvfVmware = """
        <?xml version="1.0" encoding="UTF-8"?>
        <Envelope xmlns="http://schemas.dmtf.org/ovf/envelope/1" xmlns:ovf="http://schemas.dmtf.org/ovf/envelope/1"
                  xmlns:rasd="http://schemas.dmtf.org/wbem/wscim/1/cim-schema/2/CIM_ResourceAllocationSettingData"
                  xmlns:vmw="http://www.vmware.com/schema/ovf">
          <References>
            <File ovf:id="file1" ovf:href="TEST-OVF-disk1.vmdk" ovf:size="1234"/>
            <File ovf:id="file2" ovf:href="TEST-OVF-disk2.vmdk" ovf:size="99"/>
          </References>
          <DiskSection>
            <Disk ovf:capacity="20" ovf:capacityAllocationUnits="byte * 2^30" ovf:diskId="vmdisk1" ovf:fileRef="file1" ovf:format="http://www.vmware.com/interfaces/specifications/vmdk.html#streamOptimized"/>
            <Disk ovf:capacity="1073741824" ovf:diskId="vmdisk2" ovf:fileRef="file2"/>
          </DiskSection>
          <VirtualSystem ovf:id="TEST-OVF">
            <Name>TEST-OVF</Name>
            <OperatingSystemSection ovf:id="94" vmw:osType="ubuntu64Guest"><Description>Ubuntu Linux (64-bit)</Description></OperatingSystemSection>
            <VirtualHardwareSection>
              <Item><rasd:ResourceType>3</rasd:ResourceType><rasd:VirtualQuantity>2</rasd:VirtualQuantity></Item>
              <Item><rasd:AllocationUnits>byte * 2^20</rasd:AllocationUnits><rasd:ResourceType>4</rasd:ResourceType><rasd:VirtualQuantity>3072</rasd:VirtualQuantity></Item>
              <Item><rasd:HostResource>ovf:/disk/vmdisk1</rasd:HostResource><rasd:ResourceType>17</rasd:ResourceType></Item>
              <Item><rasd:HostResource>ovf:/disk/vmdisk2</rasd:HostResource><rasd:ResourceType>17</rasd:ResourceType></Item>
              <vmw:Config ovf:required="false" vmw:key="firmware" vmw:value="efi"/>
            </VirtualHardwareSection>
          </VirtualSystem>
        </Envelope>
        """;

    [Fact]
    public void Ovf_VMware_Efi_RamCpu_ZweiPlattenMitKapazitaet()
    {
        var info = OvfReader.Read(@"C:\Temp\TEST\TEST-OVF.ovf", OvfVmware);

        Assert.Equal(ForeignSourceKind.Ovf, info.Kind);
        Assert.Equal("TEST-OVF", info.Name);
        Assert.Equal(3072, info.MemoryMB);
        Assert.Equal(2, info.ProcessorCount);
        Assert.Equal(FirmwareType.Efi, info.Firmware);
        Assert.Equal(GuestOsFamily.Linux, info.GuestOs);
        Assert.Collection(info.Disks,
            d =>
            {
                Assert.Equal(@"C:\Temp\TEST\TEST-OVF-disk1.vmdk", d.Path);
                Assert.Equal(20L << 30, d.CapacityBytes);
            },
            d => Assert.Equal(1L << 30, d.CapacityBytes));
    }

    [Fact]
    public void Ovf_OhneFirmwareAngabe_Unbekannt()
    {
        var ovf = OvfVmware.Replace("""<vmw:Config ovf:required="false" vmw:key="firmware" vmw:value="efi"/>""", "");

        var info = OvfReader.Read(@"C:\Temp\TEST\TEST-OVF.ovf", ovf);

        Assert.Equal(FirmwareType.Unknown, info.Firmware);
        Assert.Null(info.SuggestedGeneration);
    }

    [Fact]
    public void Ovf_VirtualBoxExport_FirmwareAusEingebetteterMaschine()
    {
        const string ovf = """
            <Envelope xmlns="http://schemas.dmtf.org/ovf/envelope/1" xmlns:ovf="http://schemas.dmtf.org/ovf/envelope/1"
                      xmlns:rasd="http://schemas.dmtf.org/wbem/wscim/1/cim-schema/2/CIM_ResourceAllocationSettingData"
                      xmlns:vbox="http://www.virtualbox.org/ovf/machine">
              <References><File ovf:id="file1" ovf:href="TEST-VB-disk001.vmdk"/></References>
              <DiskSection><Disk ovf:capacity="10737418240" ovf:diskId="vmdisk1" ovf:fileRef="file1"/></DiskSection>
              <VirtualSystem ovf:id="TEST-VB">
                <OperatingSystemSection ovf:id="105"><Description>Windows10_64</Description><vbox:OSType ovf:required="false">Windows10_64</vbox:OSType></OperatingSystemSection>
                <VirtualHardwareSection>
                  <Item><rasd:ResourceType>3</rasd:ResourceType><rasd:VirtualQuantity>3</rasd:VirtualQuantity></Item>
                  <Item><rasd:AllocationUnits>MegaBytes</rasd:AllocationUnits><rasd:ResourceType>4</rasd:ResourceType><rasd:VirtualQuantity>4096</rasd:VirtualQuantity></Item>
                  <Item><rasd:HostResource>/disk/vmdisk1</rasd:HostResource><rasd:ResourceType>17</rasd:ResourceType></Item>
                </VirtualHardwareSection>
                <vbox:Machine ovf:required="false" name="TEST-VB" OSType="Windows10_64">
                  <Hardware><Firmware type="EFI"/><CPU count="3"/><Memory RAMSize="4096"/></Hardware>
                </vbox:Machine>
              </VirtualSystem>
            </Envelope>
            """;

        var info = OvfReader.Read(@"C:\Temp\TEST\TEST-VB.ovf", ovf);

        Assert.Equal("TEST-VB", info.Name); // aus ovf:id, weil <Name> fehlt
        Assert.Equal(FirmwareType.Efi, info.Firmware);
        Assert.Equal(GuestOsFamily.Windows, info.GuestOs);
        Assert.Equal(4096, info.MemoryMB);
        Assert.Equal(3, info.ProcessorCount);
        Assert.Single(info.Disks);
    }

    [Theory]
    [InlineData(4096, "byte * 2^20", 4096L << 20)]
    [InlineData(2, "byte*2^30", 2L << 30)]
    [InlineData(512, "MegaBytes", 512L << 20)]
    [InlineData(100, "byte", 100)]
    public void Ovf_Einheiten(long value, string units, long expected) => Assert.Equal(expected, OvfReader.ToBytes(value, units));

    [Theory]
    [InlineData("Windows10_64", GuestOsFamily.Windows)]
    [InlineData("windows9-64", GuestOsFamily.Windows)]
    [InlineData("winNetEnterprise", GuestOsFamily.Windows)]
    [InlineData("Debian_64", GuestOsFamily.Linux)]
    [InlineData("other5xlinux-64", GuestOsFamily.Linux)]
    [InlineData("FreeBSD_64", GuestOsFamily.Other)]
    [InlineData("other", GuestOsFamily.Unknown)]
    [InlineData(null, GuestOsFamily.Unknown)]
    public void Gastsystem(string? text, GuestOsFamily expected) => Assert.Equal(expected, GuestOsClassifier.Classify(text));
}

/// <summary>Kopfdaten von Festplattendateien (aus Bytes im Speicher).</summary>
public class DiskFileInspectorTests
{
    private static byte[] Vdi(uint type, long size, bool withParent)
    {
        var header = new byte[512];
        Encoding.ASCII.GetBytes("<<< Oracle VM VirtualBox Disk Image >>>\n").CopyTo(header, 0);
        BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(64), 0xBEDA107F);
        BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(68), 0x00010001);
        BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(76), type);
        BinaryPrimitives.WriteUInt64LittleEndian(header.AsSpan(368), (ulong)size);
        if (withParent)
            Guid.NewGuid().ToByteArray().CopyTo(header, 424);
        return header;
    }

    [Fact]
    public void Vdi_Normal_GroesseUndKeinSnapshot()
    {
        var disk = DiskFileInspector.InspectVdi("TEST.vdi", new MemoryStream(Vdi(1, 8L << 30, false)));
        Assert.Equal(8L << 30, disk.CapacityBytes);
        Assert.False(disk.IsDifferencing);
    }

    [Fact]
    public void Vdi_Differenz_IstSnapshot()
    {
        var disk = DiskFileInspector.InspectVdi("TEST.vdi", new MemoryStream(Vdi(4, 1L << 30, true)));
        Assert.True(disk.IsDifferencing);
        Assert.NotNull(disk.ParentHint);
    }

    [Theory]
    [InlineData(3u, false)]
    [InlineData(4u, true)]
    public void Vhd_TypAusFusszeile(uint type, bool differencing)
    {
        var data = new byte[1024];
        var footer = data.AsSpan(512);
        Encoding.ASCII.GetBytes("conectix").CopyTo(footer);
        BinaryPrimitives.WriteUInt64BigEndian(footer[48..], 64UL << 20);
        BinaryPrimitives.WriteUInt32BigEndian(footer[60..], type);

        var disk = DiskFileInspector.InspectVhd("TEST.vhd", new MemoryStream(data));

        Assert.Equal(64L << 20, disk.CapacityBytes);
        Assert.Equal(differencing, disk.IsDifferencing);
    }

    [Fact]
    public void Vmdk_Descriptor_ExtentsUndElternplatte()
    {
        const string descriptor = """
            # Disk DescriptorFile
            version=1
            CID=fffffffe
            parentCID=12345678
            createType="twoGbMaxExtentSparse"
            parentFileNameHint="TEST-Basis.vmdk"

            # Extent description
            RW 4192256 SPARSE "TEST-000001-s001.vmdk"
            RW 4192256 SPARSE "TEST-000001-s002.vmdk"
            """;

        var info = DiskFileInspector.ParseVmdkDescriptor(descriptor);

        Assert.True(info.HasParent);
        Assert.Equal("TEST-Basis.vmdk", info.ParentHint);
        Assert.Equal(2 * 4192256L * 512, info.CapacityBytes);
        Assert.Equal(["TEST-000001-s001.vmdk", "TEST-000001-s002.vmdk"], info.Extents);
    }

    [Fact]
    public void Vmdk_OhneEltern_ParentCidFfffffff()
    {
        var info = DiskFileInspector.ParseVmdkDescriptor("# Disk DescriptorFile\nparentCID=ffffffff\ncreateType=\"monolithicFlat\"\nRW 2048 FLAT \"TEST-flat.vmdk\" 0\n");

        Assert.False(info.HasParent);
        Assert.Equal(2048L * 512, info.CapacityBytes);
    }

    [Fact]
    public void Vmdk_Einteilig_DescriptorImKopf()
    {
        var data = new byte[4096];
        Encoding.ASCII.GetBytes("KDMV").CopyTo(data, 0);
        BinaryPrimitives.WriteUInt64LittleEndian(data.AsSpan(12), 2048);     // Sektoren
        BinaryPrimitives.WriteUInt64LittleEndian(data.AsSpan(28), 1);        // Descriptor ab Sektor 1
        BinaryPrimitives.WriteUInt64LittleEndian(data.AsSpan(36), 2);        // 2 Sektoren
        Encoding.ASCII.GetBytes("# Disk DescriptorFile\nparentCID=abcdef01\nparentFileNameHint=\"Basis.vmdk\"\n").CopyTo(data, 512);

        var disk = DiskFileInspector.InspectVmdk("TEST-000001.vmdk", new MemoryStream(data));

        Assert.Equal(2048L * 512, disk.CapacityBytes);
        Assert.True(disk.IsDifferencing);
        Assert.Equal("Basis.vmdk", disk.ParentHint);
    }

    [Theory]
    [InlineData("TEST-000001.vmdk", true)]
    [InlineData("TEST-000012-s001.vmdk", true)]
    [InlineData("TEST-flat.vmdk", false)]
    [InlineData("TEST-s001.vmdk", false)]
    public void Vmdk_SnapshotName(string name, bool expected) => Assert.Equal(expected, DiskFileInspector.IsDifferencingName(name));
}
