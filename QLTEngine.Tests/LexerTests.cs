using Antlr4.Runtime;
using Newtonsoft.Json.Linq;

namespace QLTEngine.Tests
{
    [TestClass]
    public sealed class LexerTests
    {
        /// <summary>
        /// A common utilite for tokenization
        /// </summary>
        /// <param name="source">String to test</param>
        /// <returns><see cref="CommonTokenStream"/> Object</returns>
        private static CommonTokenStream Tokenization(string source)
        {
            // 1. Входные данные обёртываются в AntlrInputStream (считает строки/колонки для сообщений об ошибках)
            var input = new AntlrInputStream(source);

            // 2. Создаёшь лексер
            var lexer = new QLLexer(input);

            // 3. Оборачиваешь в поток токенов
            var tokens = new CommonTokenStream(lexer);

            // 4. Парсер берёт токены из этого потока
            //var parser = new QLParser(tokens);
            //var tree = parser.program();

            tokens.Fill(); // прогнать лексер до конца

            return tokens;
        }

        /// <summary>
        /// A common utilite to test constant tokenization
        /// </summary>
        /// <param name="source">String to test. A series of constant expressions separated by a space</param>
        /// <param name="const_type">Constant type index expected</param>
        private static void CONST_Tokenization_Success(string source, int const_type)
        {
            var tokens = Tokenization(source);

            string[] expected_tokens = source.Split(' ');

            Assert.AreEqual(expected_tokens.Length + 1, tokens.Size);

            for (int i = 0; i < expected_tokens.Length; i++)
            {
                Assert.AreEqual(expected_tokens[i], tokens.Get(i).Text);
                Assert.AreEqual(const_type, tokens.Get(i).Type);
            }
        }

        [TestMethod]
        public void CONST_INDEX_Tokenization_Success()
        {
            string source = "1i 22i 333i 4444i 55555i 666666i 7777777i 88888888i 999999999i 0i";

            CONST_Tokenization_Success(source, QLLexer.CONST_INDEX);
        }

        [TestMethod]
        public void CONST_CANDLES_Tokenization_Success()
        {
            string source = "1c 22c 333c 4444c 55555c 666666c 7777777c 88888888c 999999999c 0c";

            CONST_Tokenization_Success(source, QLLexer.CONST_CANDLES);
        }

        [TestMethod]
        public void CONST_LOTS_Tokenization_Success()
        {
            string source = "1l 22l 333l 4444l 55555l 666666l 7777777l 88888888l 999999999l 0l";

            CONST_Tokenization_Success(source, QLLexer.CONST_LOTS);
        }

        [TestMethod]
        public void CONST_PAPERS_Tokenization_Success()
        {
            string source = "1pp 22pp 333pp 4444pp 55555pp 666666pp 7777777pp 88888888pp 999999999pp 0pp";

            CONST_Tokenization_Success(source, QLLexer.CONST_PAPERS);
        }

        [TestMethod]
        public void CONST_TIME_OF_DAY_Tokenization_Success()
        {
            string source = "11:11 22:22 03:33 04:44 15:55 16:16 17:17 18:18 21:29 22:40";

            CONST_Tokenization_Success(source, QLLexer.CONST_TIME_OF_DAY);
        }

        [TestMethod]
        public void CONST_TIME_ABSOLUTE_Tokenization_Success()
        {
            string source = "11:11_11.01.11 22:22_22.02.22 03:33_31.03.33 04:44_04.04.44 15:55_15.05.55 16:16_16.06.66 17:17_17.07.77 18:18_18.08.88 21:29_19.09.99 22:40_01.12.00";

            CONST_Tokenization_Success(source, QLLexer.CONST_TIME_ABSOLUTE);
        }

        [TestMethod]
        public void CONST_NUMBER_Tokenization_Success()
        {
            string source = "1.1n 22.22n 333.333n 4444.4444n 55555.55555n 666666.666666n 7777777.7777777n 88888888.88888888n 999999999.999999999n 0.0n";

            CONST_Tokenization_Success(source, QLLexer.CONST_NUMBER);
        }

        [TestMethod]
        public void CONST_MONEY_Tokenization_Success()
        {
            string source = "1.1p 22.22p 333.333p 4444.4444p 55555.55555p 666666.666666p 7777777.7777777p 88888888.88888888p 999999999.999999999p 0.0p";

            CONST_Tokenization_Success(source, QLLexer.CONST_MONEY);
        }

        [TestMethod]
        public void CONST_PERCENTS_Tokenization_Success()
        {
            string source = "1.1% 22.22% 333.333% 4444.4444% 55555.55555% 666666.666666% 7777777.7777777% 88888888.88888888% 999999999.999999999% 0.0%";

            CONST_Tokenization_Success(source, QLLexer.CONST_PERCENT);
        }

        [TestMethod]
        public void CONST_TIME_SECONDS_Tokenization_Success()
        {
            string source = "1.1S 22.22S 333.333S 4444.4444S 55555.55555S 666666.666666S 7777777.7777777S 88888888.88888888S 999999999.999999999S 0.0S";

            CONST_Tokenization_Success(source, QLLexer.CONST_TIME_SECONDS);
        }

        [TestMethod]
        public void CONST_TIME_MINUTES_Tokenization_Success()
        {
            string source = "1.1M 22.22M 333.333M 4444.4444M 55555.55555M 666666.666666M 7777777.7777777M 88888888.88888888M 999999999.999999999M 0.0M";

            CONST_Tokenization_Success(source, QLLexer.CONST_TIME_MINUTES);
        }

        [TestMethod]
        public void CONST_TIME_HOURS_Tokenization_Success()
        {
            string source = "1.1H 22.22H 333.333H 4444.4444H 55555.55555H 666666.666666H 7777777.7777777H 88888888.88888888H 999999999.999999999H 0.0H";

            CONST_Tokenization_Success(source, QLLexer.CONST_TIME_HOURS);
        }

        [TestMethod]
        public void CONST_TIME_DAYS_Tokenization_Success()
        {
            string source = "1.1D 22.22D 333.333D 4444.4444D 55555.55555D 666666.666666D 7777777.7777777D 88888888.88888888D 999999999.999999999D 0.0D";

            CONST_Tokenization_Success(source, QLLexer.CONST_TIME_DAYS);
        }

        [TestMethod]
        public void CONST_TIME_WEEKS_Tokenization_Success()
        {
            string source = "1.1W 22.22W 333.333W 4444.4444W 55555.55555W 666666.666666W 7777777.7777777W 88888888.88888888W 999999999.999999999W 0.0W";

            CONST_Tokenization_Success(source, QLLexer.CONST_TIME_WEEKS);
        }

        [TestMethod]
        public void CONST_BOOL_Tokenization_Success()
        {
            string source = "true true false true false false false true true false";

            CONST_Tokenization_Success(source, QLLexer.CONST_BOOL);
        }

        [TestMethod]
        public void CONST_NULL_Tokenization_Success()
        {
            string source = "null null null null null null null null null null";

            CONST_Tokenization_Success(source, QLLexer.CONST_NULL);
        }

        [TestMethod]
        public void CONST_STRING_Tokenization_Success()
        {
            string source = "\"1l\" \"22l\" \"333l\" \"4444l\" \"55555l\" \"666666l\" \"7777777l\" \"88888888l\" \"999999999l\" \"0l\"";

            CONST_Tokenization_Success(source, QLLexer.CONST_STRING);
        }

        [TestMethod]
        public void DELIMITED_COMMENT_Tokenization_Success()
        {
            string source = "/*true*/ /*true*/ /*false*/ /*true*/ /*false*/ /*false*/ /*false*/ /*true*/ /*true*/ /*false*/";

            var tokens = Tokenization(source);

            Assert.AreEqual(1, tokens.Size);
        }

        [TestMethod]
        public void Tokenization_Success()
        {
            string source =
                "_x = 1i + 2c * 3l - 4pp / 5n + 6p * 7%;\n"
                + "//_x = /*1i + 2c * 3l - 4pp*/ / 5n + 6p * 7%;\n"
                + "_x = /*1i + 2c * 3l - 4pp / 5n + 6p * */7%;\n"
                + "_x = \"1i\" + 2S * 3M - 4H / 5W + 11:11_22.12.22 * 12:12;\n"
                ;

            var tokens = Tokenization(source);

            // #1 x = 1i + 2c * 3l - 4pp / 5n + 6p * 7%;
            Assert.AreEqual("_x", tokens.Get(0).Text);
            Assert.AreEqual("=", tokens.Get(1).Text);
            Assert.AreEqual("1i", tokens.Get(2).Text);
            Assert.AreEqual("+", tokens.Get(3).Text);
            Assert.AreEqual("2c", tokens.Get(4).Text);
            Assert.AreEqual("*", tokens.Get(5).Text);
            Assert.AreEqual("3l", tokens.Get(6).Text);
            Assert.AreEqual("-", tokens.Get(7).Text);
            Assert.AreEqual("4pp", tokens.Get(8).Text);
            Assert.AreEqual("/", tokens.Get(9).Text);
            Assert.AreEqual("5n", tokens.Get(10).Text);
            Assert.AreEqual("+", tokens.Get(11).Text);
            Assert.AreEqual("6p", tokens.Get(12).Text);
            Assert.AreEqual("*", tokens.Get(13).Text);
            Assert.AreEqual("7%", tokens.Get(14).Text);
            Assert.AreEqual(";", tokens.Get(15).Text);

            Assert.AreEqual(QLLexer.IDENT, tokens.Get(0).Type);
            Assert.AreEqual(QLLexer.OP_ASSIGN, tokens.Get(1).Type);
            Assert.AreEqual(QLLexer.CONST_INDEX, tokens.Get(2).Type);
            Assert.AreEqual(QLLexer.OP_PLUS, tokens.Get(3).Type);
            Assert.AreEqual(QLLexer.CONST_CANDLES, tokens.Get(4).Type);
            Assert.AreEqual(QLLexer.OP_MULT, tokens.Get(5).Type);
            Assert.AreEqual(QLLexer.CONST_LOTS, tokens.Get(6).Type);
            Assert.AreEqual(QLLexer.OP_MINUS, tokens.Get(7).Type);
            Assert.AreEqual(QLLexer.CONST_PAPERS, tokens.Get(8).Type);
            Assert.AreEqual(QLLexer.OP_DIV, tokens.Get(9).Type);
            Assert.AreEqual(QLLexer.CONST_NUMBER, tokens.Get(10).Type);
            Assert.AreEqual(QLLexer.OP_PLUS, tokens.Get(11).Type);
            Assert.AreEqual(QLLexer.CONST_MONEY, tokens.Get(12).Type);
            Assert.AreEqual(QLLexer.OP_MULT, tokens.Get(13).Type);
            Assert.AreEqual(QLLexer.CONST_PERCENT, tokens.Get(14).Type);
            Assert.AreEqual(QLLexer.SEPARATOR_SEQUENCE, tokens.Get(15).Type);

            // #2 //_x = 1i + 2c * 3l - 4pp / 5n + 6p * 7%;

            // #3 _x = /*1i + 2c * 3l - 4pp / 5n + 6p * */7%;
            Assert.AreEqual("_x", tokens.Get(16).Text);
            Assert.AreEqual("=", tokens.Get(17).Text);
            /*Assert.AreEqual("1i", tokens.Get(2).Text);
            Assert.AreEqual("+", tokens.Get(3).Text);
            Assert.AreEqual("2c", tokens.Get(4).Text);
            Assert.AreEqual("*", tokens.Get(5).Text);
            Assert.AreEqual("3l", tokens.Get(6).Text);
            Assert.AreEqual("-", tokens.Get(7).Text);
            Assert.AreEqual("4pp", tokens.Get(8).Text);
            Assert.AreEqual("/", tokens.Get(9).Text);
            Assert.AreEqual("5n", tokens.Get(10).Text);
            Assert.AreEqual("+", tokens.Get(11).Text);
            Assert.AreEqual("6p", tokens.Get(12).Text);
            Assert.AreEqual("*", tokens.Get(13).Text);*/
            Assert.AreEqual("7%", tokens.Get(18).Text);
            Assert.AreEqual(";", tokens.Get(19).Text);

            Assert.AreEqual(QLLexer.IDENT, tokens.Get(16).Type);
            Assert.AreEqual(QLLexer.OP_ASSIGN, tokens.Get(17).Type);
            Assert.AreEqual(QLLexer.CONST_INDEX, tokens.Get(2).Type);
            /*Assert.AreEqual(QLLexer.OP_PLUS, tokens.Get(3).Type);
            Assert.AreEqual(QLLexer.CONST_CANDLES, tokens.Get(4).Type);
            Assert.AreEqual(QLLexer.OP_MULT, tokens.Get(5).Type);
            Assert.AreEqual(QLLexer.CONST_LOTS, tokens.Get(6).Type);
            Assert.AreEqual(QLLexer.OP_MINUS, tokens.Get(7).Type);
            Assert.AreEqual(QLLexer.CONST_PAPERS, tokens.Get(8).Type);
            Assert.AreEqual(QLLexer.OP_DIV, tokens.Get(9).Type);
            Assert.AreEqual(QLLexer.CONST_NUMBER, tokens.Get(10).Type);
            Assert.AreEqual(QLLexer.OP_PLUS, tokens.Get(11).Type);
            Assert.AreEqual(QLLexer.CONST_MONEY, tokens.Get(12).Type);
            Assert.AreEqual(QLLexer.OP_MULT, tokens.Get(13).Type);*/
            Assert.AreEqual(QLLexer.CONST_PERCENT, tokens.Get(18).Type);
            Assert.AreEqual(QLLexer.SEPARATOR_SEQUENCE, tokens.Get(19).Type);

            // #4 _x = \"1i\" + 2S * 3M - 4H / 5W + 11:11_22.12.22 * 12:12;
            Assert.AreEqual("_x", tokens.Get(20).Text);
            Assert.AreEqual("=", tokens.Get(21).Text);
            Assert.AreEqual("\"1i\"", tokens.Get(22).Text);
            Assert.AreEqual("+", tokens.Get(23).Text);
            Assert.AreEqual("2S", tokens.Get(24).Text);
            Assert.AreEqual("*", tokens.Get(25).Text);
            Assert.AreEqual("3M", tokens.Get(26).Text);
            Assert.AreEqual("-", tokens.Get(27).Text);
            Assert.AreEqual("4H", tokens.Get(28).Text);
            Assert.AreEqual("/", tokens.Get(29).Text);
            Assert.AreEqual("5W", tokens.Get(30).Text);
            Assert.AreEqual("+", tokens.Get(31).Text);
            Assert.AreEqual("11:11_22.12.22", tokens.Get(32).Text);
            Assert.AreEqual("*", tokens.Get(33).Text);
            Assert.AreEqual("12:12", tokens.Get(34).Text);
            Assert.AreEqual(";", tokens.Get(35).Text);

            Assert.AreEqual(QLLexer.IDENT, tokens.Get(20).Type);
            Assert.AreEqual(QLLexer.OP_ASSIGN, tokens.Get(21).Type);
            Assert.AreEqual(QLLexer.CONST_STRING, tokens.Get(22).Type);
            Assert.AreEqual(QLLexer.OP_PLUS, tokens.Get(23).Type);
            Assert.AreEqual(QLLexer.CONST_TIME_SECONDS, tokens.Get(24).Type);
            Assert.AreEqual(QLLexer.OP_MULT, tokens.Get(25).Type);
            Assert.AreEqual(QLLexer.CONST_TIME_MINUTES, tokens.Get(26).Type);
            Assert.AreEqual(QLLexer.OP_MINUS, tokens.Get(27).Type);
            Assert.AreEqual(QLLexer.CONST_TIME_HOURS, tokens.Get(28).Type);
            Assert.AreEqual(QLLexer.OP_DIV, tokens.Get(29).Type);
            Assert.AreEqual(QLLexer.CONST_TIME_WEEKS, tokens.Get(30).Type);
            Assert.AreEqual(QLLexer.OP_PLUS, tokens.Get(31).Type);
            Assert.AreEqual(QLLexer.CONST_TIME_ABSOLUTE, tokens.Get(32).Type);
            Assert.AreEqual(QLLexer.OP_MULT, tokens.Get(33).Type);
            Assert.AreEqual(QLLexer.CONST_TIME_OF_DAY, tokens.Get(34).Type);
            Assert.AreEqual(QLLexer.SEPARATOR_SEQUENCE, tokens.Get(35).Type);
        }
    }
}
