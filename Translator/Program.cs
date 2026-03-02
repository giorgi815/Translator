namespace Translator
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var enterWordsToTranslate = Console.ReadLine();
            

            var translator = TranslatorTo();

            if (translator.ContainsKey(enterWordsToTranslate))
            {
                Console.WriteLine($"{enterWordsToTranslate}:{translator[enterWordsToTranslate]}");
            }
            else
            {
                Console.WriteLine("This word isn't in lexicon\n add this word");
                var enterTranslatedWord = Console.ReadLine();
                File.AppendAllText("C:\\Users\\gioch\\source\\repos\\Translator\\Translator\\EnglishToGerman.txt",$"{enterWordsToTranslate}-{enterTranslatedWord}\n");
            }
            
        }

        public static Dictionary<string,string> TranslatorTo()
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            string[] lexicon = File.ReadAllLines("C:\\Users\\gioch\\source\\repos\\Translator\\Translator\\EnglishToGerman.txt");

            foreach (var words in lexicon)
            {
                string[] split = words.Split('-');

                if (split.Length == 2)
                {

                    string english = split[0].Trim().ToLower();
                    string german = split[1].Trim().ToLower();
                    dictionary[english] = german;
                }

                else
                {
                    Console.WriteLine("Add this word to lexicon");
                }
            }

            return dictionary;
        }





    }
}
