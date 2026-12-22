namespace clope;

internal class Output_
{
    public static List<Output> TrOut { get; private set; } = [];

    public static void Init(int transactionsCount)
    {
        TrOut = Enumerable.Range(0, transactionsCount).Select(x => new Output { TransactionIdx = x }).ToList();
    }

    public static List<Output> Order()
    {
        TrOut = [.. TrOut.OrderBy(x => x.ClusterId)];
        for (int i = 0; i < TrOut.Count; i++)
        {
            if (i == TrOut.Count - 1) break;
            var diff = TrOut[i + 1].ClusterId - TrOut[i].ClusterId;
            if (diff > 1)
            {
                for (int j = i; j < TrOut.Count; j++)
                {
                    TrOut[j].ClusterId -= diff;
                }
            }
        }
        return TrOut;
    }
}
