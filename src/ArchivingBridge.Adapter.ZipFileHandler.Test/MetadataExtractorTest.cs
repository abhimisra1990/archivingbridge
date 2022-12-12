namespace Bosch.Nexeed.ArchivingBridge.Adapter.ZipFileHandler.Test
{
  [TestClass]
  public class MetadataExtractorTest
  {
    private const string ConfigFileNameTestBase = ".\\UtConfig\\TestBase.Settings.xml";
    private const string ConfigFileNameIxattr = ".\\UtConfig\\IXATTR.Settings.xml";

    private const string TestFilesArchive = ".\\TestFiles\\Test.zip";

    private static Dictionary<string, string> _dictUnitTestSettings;

    private readonly Mutex _utMutex = new Mutex(true, "QualityDataZipParserTestMutex");

    [ClassInitialize]
    public static void ClassInitialize(TestContext context)
    {
      //_dictUnitTestSettings = ProgramUtAccessor.InitConfigurationUt(ConfigFileNameTestBase);

      Utils.PrepareTestPathStructure(_dictUnitTestSettings["TestPathRoot"], TestFilesArchive);
    }

    [TestInitialize]
    public void Initialize()
    {
      _utMutex.WaitOne(TimeSpan.FromSeconds(30));

      //Utils.ExecCmd(_dictUnitTestSettings["Cmd.RemoveDestAndResFiles"]);
      Utils.ExecCmd(_dictUnitTestSettings["Cmd.RemoveLogFiles"]);
      Utils.ExecCmd(_dictUnitTestSettings["Cmd.CopySampleFilesToSource"]);

      Thread.Sleep(3000);
    }

    [TestCleanup]
    public void Cleanup()
    {
      _utMutex.ReleaseMutex();
    }
  }
}