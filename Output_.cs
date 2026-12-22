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
        for (int i = 0; i < trOut.Count; i++)
        {
            if (i == trOut.Count - 1) break;
            var diff = trOut[i + 1].ClusterId - trOut[i].ClusterId;
            if (diff > 1)
            {
                for (int j = i; j < trOut.Count; j++)
                {
                    trOut[j].ClusterId -= diff;
                }
            }
        }
        return trOut;
    }
}
