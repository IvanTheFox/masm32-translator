using Translator.Model;
using Translator.ViewModel;
using Translator.View;

namespace Translator
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            TranslatorModel model = new();
            TranslatorForm view = new();
            TranslatorViewModel vm = new(view, model);
            
            Application.Run(view);
        }
    }
}