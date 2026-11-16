namespace Translator.View
{
    public interface ITranslatorView
    {
        event Action? RunCodeRequest;
        event Action<string>? FileOpened;
        event Action? SaveFileRequest;
        event Action? CloseFileRequest;
        
        string CurrentFile { get; set; }
        string CurrentCode { get; set; }
        string OutputText { set; }
    }
}
