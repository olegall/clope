namespace clope;

internal class Output_
{
    public static List<Output> trOut = [];

    public static void Init(int transactionsCount)
    {
        for (int i = 0; i < transactionsCount; i++) trOut.Add(new Output { TransactionIdx = i });
    }

    public static List<Output> Order()
    {
        trOut = trOut.OrderBy(x => x.ClusterId).ToList();
        //var a1 = trOut.OrderBy(x => x.ClusterId).ToList().Select(x => x.ClusterId).Distinct();
        for (int i = 0; i < trOut.Count; i++)
        {
            if (i == trOut.Count-1) break;

            if (/*i < trOut.Count - 1 &&*/ trOut[i + 1].ClusterId - trOut[i].ClusterId == 2)
            {
                //while (i < transactionOut.Count)
                for (int j = i; j < trOut.Count; j++)
                {
                    trOut[j].ClusterId--;
                }
            }
        }
        return trOut;
    }
}
