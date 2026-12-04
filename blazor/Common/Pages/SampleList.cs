namespace BlazorDemos
{
    internal partial class SampleConfig
    {
        internal SampleConfig()
        {
#if SERVER
#endif
            SampleBrowser.SampleList.Add(new SampleList
            {
                Name = "Diagram",
                Category = "Diagrams",
                Directory = "Diagram",
                Samples = Diagram,
                ControllerName = "Diagram",
                DemoPath = "diagram/flowchart",
            });
#if SERVER
#endif
        }
    }
}

