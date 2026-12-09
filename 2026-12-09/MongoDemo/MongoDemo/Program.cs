using MongoDB.Driver;
using MongoDemo;

Console.WriteLine("Hello, World!");

// Connect to MongoDB Server
var mongoClient = new MongoClient("mongodb://localhost:27017");

const string databaseName = "pg2";
var dbExists = mongoClient.ListDatabaseNames().ToList().Contains(databaseName);
if(!dbExists)
    throw new Exception($"Database '{databaseName}' not found");
var database = mongoClient.GetDatabase(databaseName);
Console.WriteLine("Connected to database " + database.DatabaseNamespace);

// Obtain handle to collection
const string collectionName = "testcollection";
var collectionExists = database.ListCollectionNames().ToList().Contains(collectionName);
if(!collectionExists)
    throw new Exception($"Collection '{collectionName}' not found");
var coll = database.GetCollection<DemoModel>(collectionName);
Console.WriteLine("Obtained handle to collection " + coll.CollectionNamespace);
/*
var toCreate = new DemoModel
{
    MijnVeldText = "Tekst",
    MijnVeldNumber = 4.2,
    MijnVeldBool = true,
    MijnVeldLeeg = null,
    MijnVeldArrayInts = [1, 2, 3],
    MijnVeldObject = new DemoModelObjectProp
    {
        MijnObjectVeld = "Hallo"
    }
};

coll.InsertOne(toCreate);

var read = coll.Find(d => d.MijnVeldText == "Tekst").First();
Console.WriteLine($"Read object with {read.Id}");

read.MijnVeldText = "Tekst Updated";
coll.ReplaceOne(d => d.Id == read.Id, read);

var readToDelete = coll.Find(d => d.MijnVeldNumber == 55.0).First();

coll.DeleteOne(d => d.Id == readToDelete.Id);

var readToUpdate = coll.Find(d => d.MijnVeldText == "Tekst").First();
coll.UpdateOne( f => f.Id == readToUpdate.Id, Builders<DemoModel>.Update
    .Set( d => d.MijnVeldText, "Tekst Updated 2")
    .Set( d => d.MijnVeldBool, true));
*/

var simpleFilter = Builders<DemoModel>.Filter.Eq(d => d.MijnVeldText, "Tekst Updated 2");
var result= coll.Find(simpleFilter).ToList();
Console.WriteLine($"Filter found {result.Count} results");

var compositeFilter = Builders<DemoModel>.Filter.And(
    Builders<DemoModel>.Filter.Eq(d => d.MijnVeldText, "Tekst Updated 2"),
    Builders<DemoModel>.Filter.Lt(d => d.MijnVeldNumber, 100)
    );
var cresult= coll.Find(compositeFilter).ToList();
Console.WriteLine($"Filter found {cresult.Count} results");

var compositeFilterComplex = Builders<DemoModel>.Filter.And(
    Builders<DemoModel>.Filter.Eq(d => d.MijnVeldText, "Tekst Updated 2"),
    Builders<DemoModel>.Filter.Lt(d => d.MijnVeldNumber, 100),
    Builders<DemoModel>.Filter.Or(
        Builders<DemoModel>.Filter.Gt(d => d.MijnVeldNumber, 5),
        Builders<DemoModel>.Filter.Eq(d => d.MijnVeldBool, false))
);
var cresultcomplex= coll.Find(compositeFilterComplex).ToList();
Console.WriteLine($"Filter found {cresultcomplex.Count} results");