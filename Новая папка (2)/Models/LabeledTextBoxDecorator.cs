using System;

namespace LabeledTextBoxDecoratorApp.Models
{
    public abstract class ДекораторПоляВведення : LabeledTextBox
    {
        protected LabeledTextBox ПолеВведення;

        protected ДекораторПоляВведення(LabeledTextBox поле)
            : base(поле.Заголовок, поле.Текст)
        {
            ПолеВведення = поле;
        }
    }

    public class ДекораторКонсолі : ДекораторПоляВведення
    {
        public ДекораторКонсолі(LabeledTextBox поле) : base(поле) { }

        public override string Відобразити()
        {
            string результат = ПолеВведення.Відобразити();
            Console.WriteLine("=== ДАНІ ПОЛЯ ВВЕДЕННЯ ===");
            Console.WriteLine(результат);
            Console.WriteLine("=========================");
            return результат;
        }
    }

    public class ВізуальнийДекоратор : ДекораторПоляВведення
    {
        public ВізуальнийДекоратор(LabeledTextBox поле) : base(поле) { }

        public override string Відобразити()
        {
            return "ВІЗУАЛЬНЕ ВІДОБРАЖЕННЯ" + Environment.NewLine
                 + ПолеВведення.Відобразити();
        }
    }
}
