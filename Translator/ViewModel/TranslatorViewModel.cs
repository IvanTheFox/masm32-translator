using Translator.Exceptions;
using Translator.Model;
using Translator.View;

namespace Translator.ViewModel
{
    public class TranslatorViewModel
    {
        private readonly ITranslatorView _view;
        private readonly TranslatorModel _model;
        public TranslatorViewModel(ITranslatorView view, TranslatorModel model)
        {
            _view = view;
            _model = model;

            _view.SaveFileRequest += OnSaveFileRequest;
            _view.FileOpened += OnFileOpened;
            _view.CloseFileRequest += OnCloseFileRequest;
            _view.RunCodeRequest += OnRunCodeRequest;

            _model.Output.OutputChanged += OnOutputChanged;
        }

        private void OnSaveFileRequest()
        {
            try
            {
                _model.SaveFile(_view.CurrentCode);
            }
            catch (AppException ex)
            {
                _model.Output.Print(ex.Message);
                return;
            }

            _model.Output.Print($"Файл {_model.CurrentFile} сохранён.");
            _view.CurrentFile = _model.CurrentFile!;
        }

        private void OnFileOpened(string path)
        {
            string content;
            try
            {
                content = _model.OpenFile(path);
            }
            catch (AppException ex)
            {
                _model.Output.Print(ex.Message);
                return;
            }

            _model.Output.Print($"Открыт файл {path}.");
            _view.CurrentFile = _model.CurrentFile!;
            _view.CurrentCode = content;
        }

        private void OnCloseFileRequest()
        {
            _model.CloseFile();
            _view.CurrentFile = "...";
        }

        private void OnRunCodeRequest()
        {
            try
            {
                _model.RunCode(_view.CurrentCode);
            }
            catch (AppException ex)
            {
                _model.Output.Print(ex.Message);
                return;
            }
        }

        private void OnOutputChanged() => _view.OutputText = _model.Output.GetMessages();
    }
}
