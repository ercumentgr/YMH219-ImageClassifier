namespace ImageClassifier;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        if (args is ["--egit", var projeDizini])
        {
            ModelEgitimi.Calistir(projeDizini);
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}
