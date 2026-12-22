using clope;

var data = MushroomDataSet.Normalize("data\\agaricus-lepiota.data");
var result = Clope.Clusterize(data.ToList());
var debug = 0;