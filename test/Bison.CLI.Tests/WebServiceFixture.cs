using System.Diagnostics;

//starts the csv web service once, for all the tests that need it
public class WebServiceFixture : IDisposable {
    public string Url { get; }
    private readonly Process service;
    private readonly DirectoryInfo tempDirectory;

    public WebServiceFixture() {
        tempDirectory = Directory.CreateTempSubdirectory();
        Url = $"http://localhost:{EndToEndTests.GetFreePort()}";
        service = EndToEndTests.StartService(tempDirectory.FullName, Url);

        //BisonService reads this to find the web service
        Environment.SetEnvironmentVariable("BISON_SERVICE_URL", Url);
    }

    public void Dispose() {
        service.Kill(entireProcessTree: true);
        service.WaitForExit();
        service.Dispose();
        Directory.Delete(tempDirectory.FullName, recursive: true);
    }
}

//tests in this collection share one web service and run one at a time
[CollectionDefinition("Web service tests")]
public class WebServiceCollection : ICollectionFixture<WebServiceFixture> {
}
