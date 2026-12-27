namespace clope;

internal static class Clope
{
    private const double rep = 2.6;
    public static List<double> timesLocalMs = [];
    public static List<Output> Clusterize(List<int[]> transactions)
    {
        var now = DateTime.Now;
        var clusters = new List<Cluster>();
        Result.Init(transactions.Count);

        #region Phase1
        AddNewCluster(clusters);
        foreach (var tr in transactions) // for по кластерам внешний, for по транзакциям внутренний
        {
            double maxDelta = 0;
            var iBestCluster = 0;
            for (var i = 0; i < clusters.Count; i++)
            {
                var da = DeltaAdd(clusters[i], tr);
                if (da > maxDelta)
                {
                    maxDelta = da;
                    iBestCluster = i;
                }
            }
            //var iBestCluster = clusters.IndexOf(clusters.MaxBy(x => DeltaAdd(x, tr)));
            #region temp
            AddNewClusterIfBestIsEmpty(clusters, iBestCluster);

            clusters[iBestCluster].Transactions.Add(tr); //i=0
            clusters[iBestCluster].RecalcAdd(tr);

            var idx = transactions.IndexOf(tr);
            Result.TrOut.First(x => x.TransactionIdx == idx).ClusterId = iBestCluster;
            #endregion
        }
        var total = (DateTime.Now - now).TotalSeconds;

        //var phase_1_res = Test(clusters);
        #endregion
        #region Phase2
        var moved = true;
        while (moved)
        {
            moved = false;
            foreach (var tr in transactions)
            {
                double maxDelta = 0;
                var iBestCluster = 0;
                var act = clusters.First(x => x.Transactions.Contains(tr)); // какой-то кластер в любом случае будет содержать тр-ю, т.к. кластеры сформированы тр-ми в фазе 1
                var dr = DeltaRemove(act, tr);
                for (var i = 0; i < clusters.Count; i++)
                {
                    if (clusters[i] == act) continue;

                    var da = DeltaAdd(clusters[i], tr);
                    if (da + dr > maxDelta)
                    {
                        maxDelta = da + dr;
                        iBestCluster = i;
                    }
                }
                // TODO преобразовать в словарь, искать по и-су
                //var iBestCluster = clusters.IndexOf(clusters.Where(x => x != act).MaxBy(x => { maxDelta = DeltaAdd(x, tr) + DeltaRemove(act, tr); return maxDelta; }));

                //clusters.Remove(act);
                //var iBestCluster = clusters.IndexOf(clusters.MaxBy(x => DeltaAdd(x, tr) + dr));
                if (maxDelta > 0)
                {
                    AddNewClusterIfBestIsEmpty(clusters, iBestCluster);

                    act.Transactions.Remove(tr);
                    act.RecalcRemove(tr);

                    clusters[iBestCluster].Transactions.Add(tr);
                    clusters[iBestCluster].RecalcAdd(tr);

                    var idx = transactions.IndexOf(tr);
                    Result.TrOut.First(x => x.TransactionIdx == idx).ClusterId = iBestCluster;

                    moved = true;
                }
            }
        }
        #endregion
        RemoveEmptyClusters(ref clusters);
        var sum2 = timesLocalMs.Sum()/1000;
        var total2 = (DateTime.Now - now).TotalSeconds;
        var phase_1_2_res = Test(clusters);
        #region test output
        //var transactionOut = Output_.Order();
        //var cluster0_ = transactionOut.Where(x => x.ClusterId == 0).Count();
        //var cluster1_ = transactionOut.Where(x => x.ClusterId == 1).Count();
        //var cluster2_ = transactionOut.Where(x => x.ClusterId == 2).Count();
        //var cluster3_ = transactionOut.Where(x => x.ClusterId == 3).Count();
        //var cluster4_ = transactionOut.Where(x => x.ClusterId == 4).Count();
        //var cluster5_ = transactionOut.Where(x => x.ClusterId == 5).Count();
        //var cluster6_ = transactionOut.Where(x => x.ClusterId == 6).Count();
        //var cluster7_ = transactionOut.Where(x => x.ClusterId == 7).Count();
        //var cluster8_ = transactionOut.Where(x => x.ClusterId == 8).Count();
        //var cluster9_ = transactionOut.Where(x => x.ClusterId == 9).Count();
        //var cluster10_ = transactionOut.Where(x => x.ClusterId == 10).Count();
        //var cluster11_ = transactionOut.Where(x => x.ClusterId == 11).Count();
        //var cluster12_ = transactionOut.Where(x => x.ClusterId == 12).Count();
        //var cluster13_ = transactionOut.Where(x => x.ClusterId == 13).Count();
        //var cluster14_ = transactionOut.Where(x => x.ClusterId == 14).Count();
        //var cluster15_ = transactionOut.Where(x => x.ClusterId == 15).Count();
        //var cluster16_ = transactionOut.Where(x => x.ClusterId == 16).Count();
        //var cluster17_ = transactionOut.Where(x => x.ClusterId == 17).Count();
        //var cluster18_ = transactionOut.Where(x => x.ClusterId == 18).Count();
        //var cluster19_ = transactionOut.Where(x => x.ClusterId == 19).Count();
        //var cluster20_ = transactionOut.Where(x => x.ClusterId == 20).Count();
        //var cluster21 = transactionOut.Where(x => x.ClusterId == 21).Count();
        //var cluster22 = transactionOut.Where(x => x.ClusterId == 22).Count();
        #endregion

        return Result.Order();
    }

    /// <summary>
    /// Лучший кластер - пустой? (транзакция максимально отличается от транзакций в других кластерах). Текущий пустой кластер теперь задействуется. Нужен новый пустой
    /// TODO неочевидно. Переписать, см. оф доку put t in an existing cluster or a new cluster
    /// </summary>
    private static void AddNewClusterIfBestIsEmpty(List<Cluster> clusters, int iBestCluster)
    {
        if (clusters[iBestCluster].N == 0) AddNewCluster(clusters);
    }

    private static double DeltaAdd(Cluster C, int[] tr)
    {
        if (C.N == 0) return tr.Length / tr.Length.P(rep);

        var Wnew = C.Hist.Keys.Count;
        var Snew = C.S + tr.Length;
        foreach (var item in tr)
        {
            if (!C.Hist.ContainsKey(item)) Wnew++;
        }
        var res = Snew * (C.N + 1) / Wnew.P(rep) - C.S * C.N / C.Hist.Count.P(rep);
        //var res = Snew * (C.N + 1) / Math.Pow(Wnew, r) - C.S * C.N / Math.Pow(hg.Count/*C.W*/, r);
        return res;
    }

    private static double DeltaRemove(Cluster C, int[] tr)
    {
        var Wnew = C.Hist.Keys.Count;
        var Snew = C.S - tr.Length;
        foreach (var item in tr)
        {
            if (!C.Hist.ContainsKey(item)) Wnew--;
        }
        var res = Snew * (C.N - 1) / Wnew.P(rep) - C.S * C.N / C.Hist.Count.P(rep);
        return res;
    }

    private static void AddNewCluster(List<Cluster> clusters) => clusters.Add(new Cluster());

    private static void RemoveEmptyClusters(ref List<Cluster> clusters) =>
        clusters = clusters.Where(x => x.N > 0).ToList();
    
    private static List<string> Test(List<Cluster> clusters)
    {
        var strs = new List<string>();
        foreach (var cl in clusters)
        {
            var str = "";
            foreach (var tr in cl.Transactions)
            {
                foreach (var el in tr)
                {
                    str += el < 10 ? "0" + el + " " : el + " ";
                }
                str += Environment.NewLine;
            }
            strs.Add(str);
        }
        return strs;
        //clusters[0].Transactions.Select(tr => tr.Select(el => el))
    }
}