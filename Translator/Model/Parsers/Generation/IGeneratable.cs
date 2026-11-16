using System.Text;

namespace Translator.Model.Parsers.Generation
{
    public interface IGeneratable
    {
        public void GenerateInstructions(StringBuilder instructions);
    }
}
