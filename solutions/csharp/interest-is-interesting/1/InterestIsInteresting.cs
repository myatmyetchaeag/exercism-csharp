static class SavingsAccount
{
    public static float InterestRate(decimal balance)
    {
        float interestRate = 0.0f;
        if(balance < 0){
            interestRate =  3.213f;
        }else if (balance >= 0 && balance < 1000){
            interestRate = 0.5f;
        }else if (balance >= 1000 && balance < 5000){
            interestRate =  1.621f;
        }else if (balance >= 5000){
            interestRate =  2.475f;
        }

        return interestRate;
    }

    public static decimal Interest(decimal balance) => balance * (decimal)InterestRate(balance) / 100m;

    public static decimal AnnualBalanceUpdate(decimal balance) => balance + Interest(balance);

    public static int YearsBeforeDesiredBalance(decimal balance, decimal targetBalance)
    {
        int remainingYear = 0;
        while(balance < targetBalance){
            balance =  AnnualBalanceUpdate(balance);
            remainingYear++;
        }
        return remainingYear;
    }
}
