namespace UtilityBot.Extensions;

public static class CalculatorExtension
{
    public static string SumNumber(string message)
    {
        var numArray = message.Split(' ');
        int ans = 0;
        foreach (var num in numArray)
        {
            try
            {
                ans += Convert.ToInt32(num);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return "Ошибка. В сообщении есть что-то кроме цифр";
            }
        }
        return "Сумма чисел в сообщении: " + ans.ToString();
    }
}
