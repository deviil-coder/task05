/*Exception في C# هي طريقة بنستخدمها علشان نتعامل مع الأخطاء اللي ممكن تحصل أثناء تشغيل البرنامج، بدل ما البرنامج يوقف فجأة.
الفكرة إن مش كل الأخطاء نقدر نمنعها قبل التشغيل، زي إن المستخدم يدخل بيانات غلط أو يحصل قسمة على صفر، فهنا بييجي دور ال Exception Handling.
بنستخدم tRY علشان نحط جواه الكود اللي ممكن يسبب مشكلة، ولو حصل خطأ البرنامج بينتقل مباشرة  catch بدل ما ينهار.
في catch بنقدر نحدد نوع الخطأ ونتعامل معاه أو نعرض رسالة مناسبة للمستخدم توضح له المشكلة.
كمان في finally، ودي بتتنفذ في كل الحالات سواء حصل خطأ او لا، وغالبًا بنستخدمها في تنظيف الموارد زي قفل الملفات أو إنهاء اتصال معين.
 بتخلي البرنامج أكثر منظم اكتر
ده كل الي فهمته عن ال
EXCE[TION.
*/
using System;
using System.Collections.Generic;

internal class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Enter numbers with space:");
            string input = Console.ReadLine();

            string[] values = input.Split(' ');
            List<int> numbers = new List<int>();

            foreach (string value in values)
            {
                int num = int.Parse(value);

                if (numbers.Contains(num))
                {
                    throw new Exception("Duplicate number found: " + num);
                }

                numbers.Add(num);
            }

            Console.WriteLine("No duplicates found");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error");
        }
    }
}
//واستخدمت FOREACH بعد ما عملت سيرش وفهمته طبعا