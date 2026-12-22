double[] monthlyWithdrawals = { 50, 200, 30, 120, 80, 40 };
double komission = 0.01;
double withdrawalfee = 0;
double totalWithdrawnAmount = 0;
double totalWithdrawalFee = 0;
double totalDebitedAmount = 0;
double maxWithdrawal = 0;
int withdrawalsOver100Count = 0;
double minKommissionFee = 0.5;
int minFeeWithdrawalCount = 0;
for (int i = 0; i < monthlyWithdrawals.Length; i++)
{
   withdrawalfee = monthlyWithdrawals[i] * komission;
    if(withdrawalfee < 0.5)
    {
        withdrawalfee = 0.5;
    }
    Console.WriteLine($"{i + 1}. {monthlyWithdrawals[i]} Azn - komissiya: {withdrawalfee} Azn");
    totalWithdrawnAmount += monthlyWithdrawals[i];
    totalWithdrawalFee += withdrawalfee;
    totalDebitedAmount += monthlyWithdrawals[i] + withdrawalfee;
    if (monthlyWithdrawals[i] > maxWithdrawal)
    {
        maxWithdrawal = monthlyWithdrawals[i];
    }
    if (monthlyWithdrawals[i] > 100)
    {
        withdrawalsOver100Count++;
    }
    
}
Console.WriteLine($"Cixarilan: {totalWithdrawnAmount:F2} Azn");
Console.WriteLine($"Komissiya: {totalWithdrawalFee:F2} Azn");
Console.WriteLine($"Kartdan silinen: {totalDebitedAmount:F2} Azn");
Console.WriteLine($"En boyuk cixaris: {maxWithdrawal:F2} Azn");
Console.WriteLine($"100 Azn ve daha cox cixaris sayi: {withdrawalsOver100Count}");
for(int i = 0; i < monthlyWithdrawals.Length; i++)
{
    withdrawalfee = monthlyWithdrawals[i] * komission;
    if (withdrawalfee < 0.5)
    {
        withdrawalfee = 0.5;
    }
    if (withdrawalfee == minKommissionFee)
    {
        minFeeWithdrawalCount++;
    }
}
Console.WriteLine($"Minimal komissiya tutulan: {minFeeWithdrawalCount}");
