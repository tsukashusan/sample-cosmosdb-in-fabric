using Azure.Identity;
using System.Net;

// Cosmos DB接続情報（環境変数から取得することを推奨）
string EndpointUri = Environment.GetEnvironmentVariable("COSMOS_ENDPOINT") ?? "https://localhost:443/";
string DatabaseId = "cos1";
string ContainerId = "category";
string PartitionKey = "category";

var httpClient = new HttpClient();

try
{
    Console.WriteLine("=== Cosmos DB サンプルアプリケーション (RBAC認証) ===\n");

    // RBAC認証を使用したCosmos Clientの作成
    // DefaultAzureCredentialは以下の順序で認証を試みます：
    // 1. 環境変数
    // 2. マネージドID
    // 3. Visual Studio
    // 4. Azure CLI
    // 5. Azure PowerShell
    AzureCliCredential credential = new();
    var token = credential.GetToken(
        new Azure.Core.TokenRequestContext(
            new[] { "https://cosmos.azure.com/.default" }
        )
    );

    //using CosmosClient cosmosClient = new CosmosClient(
    //    EndpointUri,
    //    credential);
    //
    await ListDatabases(EndpointUri, token.Token);
    Console.WriteLine("Cosmos DBに接続しました（RBAC認証使用）\n");

    // コンテナーの作成
    await CreateDatabaseAndContainerAsync(EndpointUri, DatabaseId, ContainerId, PartitionKey, DatabaseThoughputMode.none, token.Token);

    // サンプルデータの作成
    await CreateItemsAsync(EndpointUri, DatabaseId, ContainerId, PartitionKey, token.Token);

    await ListDocuments(EndpointUri, DatabaseId, PartitionKey, ContainerId, token.Token);
    // データの読み取り
    //await ReadItemsAsync(cosmosClient);
//
    //// データのクエリ
    //await QueryItemsAsync(cosmosClient);
//
    //// データの更新
    //await UpdateItemAsync(cosmosClient);
//
    //// データの削除
    //await DeleteItemAsync(cosmosClient);

    Console.WriteLine("\n=== 処理が完了しました ===");
}
catch (Azure.Identity.AuthenticationFailedException authEx)
{
    Console.WriteLine($"認証エラー: {authEx.Message}");
    Console.WriteLine("\n以下を確認してください：");
    Console.WriteLine("1. Azure CLIでログインしているか: az login");
    Console.WriteLine("2. Cosmos DBアカウントに適切なRBACロールが割り当てられているか");
    Console.WriteLine("   - Cosmos DB Built-in Data Contributor");
    Console.WriteLine("   - または Cosmos DB Built-in Data Reader");
}
catch (Exception ex)
{
    Console.WriteLine($"エラー: {ex.Message}");
    Console.WriteLine($"詳細: {ex.StackTrace}");
}

async Task CreateDatabaseAndContainerAsync(string endpointUri, string databaseId, string containerId, string partitionKey, DatabaseThoughputMode mode, string token)
{
    Console.WriteLine($"データベース '{databaseId}' を作成中...");

    // データベースの作成（存在しない場合）
    //await CreateContainer(endpointUri, databaseId, databaseId, partitionKey, mode, token);
    Console.WriteLine($"データベース '{databaseId}' が準備できました\n");

    // コンテナーの作成（存在しない場合）
    Console.WriteLine($"コンテナー '{containerId}' を作成中...");
    await CreateContainer(endpointUri, databaseId, ContainerId, partitionKey, mode, token);
    Console.WriteLine($"コンテナー '{containerId}' が準備できました\n");
}

async Task CreateItemsAsync(string endpointUri, string databaseId, string containerId, string partitionKey, string token)
{

    Console.WriteLine("サンプルアイテムを作成中...\n");

    var item1 = new Product
    {
        Id = Guid.NewGuid().ToString(),
        Category = "Electronics",
        Name = "ノートパソコン",
        Price = 89000,
        Description = "高性能ノートパソコン"
    };

    var item2 = new Product
    {
        Id = Guid.NewGuid().ToString(),
        Category = "Electronics",
        Name = "スマートフォン",
        Price = 65000,
        Description = "最新のスマートフォン"
    };

    var item3 = new Product
    {
        Id = Guid.NewGuid().ToString(),
        Category = "Books",
        Name = "プログラミング入門",
        Price = 3500,
        Description = "初心者向けプログラミング書籍"
    };

    await CreateDocument(endpointUri, databaseId, containerId, "Electronics", item1, token);
    Console.WriteLine($"アイテム作成: {item1.Name} (ID: {item1.Id})");

    await CreateDocument(endpointUri, databaseId, containerId, "Electronics", item2, token);
    Console.WriteLine($"アイテム作成: {item2.Name} (ID: {item2.Id})");

    await CreateDocument(endpointUri, databaseId, containerId, "Books", item3, token);
    Console.WriteLine($"アイテム作成: {item3.Name} (ID: {item3.Id})");

    Console.WriteLine();
}

//async Task ReadItemsAsync(CosmosClient cosmosClient)
//{
//    Container container = cosmosClient.GetContainer(DatabaseId, ContainerId);
//
//    Console.WriteLine("アイテムを読み取り中...\n");
//
//    // コンテナー内のすべてのアイテムを取得
//    using FeedIterator<Product> feed = container.GetItemQueryIterator<Product>();
//
//    while (feed.HasMoreResults)
//    {
//        FeedResponse<Product> response = await feed.ReadNextAsync();
//        foreach (Product product in response)
//        {
//            Console.WriteLine($"読み取り: {product.Name} - ¥{product.Price:N0} (カテゴリ: {product.Category})");
//        }
//    }
//
//    Console.WriteLine();
//}
//
//async Task QueryItemsAsync(CosmosClient cosmosClient)
//{
//    Container container = cosmosClient.GetContainer(DatabaseId, ContainerId);
//
//    Console.WriteLine("クエリ実行: Electronics カテゴリの商品を検索...\n");
//
//    var queryDefinition = new QueryDefinition(
//        "SELECT * FROM c WHERE c.category = @category")
//        .WithParameter("@category", "Electronics");
//
//    using FeedIterator<Product> feed = container.GetItemQueryIterator<Product>(queryDefinition);
//
//    while (feed.HasMoreResults)
//    {
//        FeedResponse<Product> response = await feed.ReadNextAsync();
//        foreach (Product product in response)
//        {
//            Console.WriteLine($"検索結果: {product.Name} - ¥{product.Price:N0}");
//        }
//    }
//
//    Console.WriteLine();
//}
//
//async Task UpdateItemAsync(CosmosClient cosmosClient)
//{
//    Container container = cosmosClient.GetContainer(DatabaseId, ContainerId);
//
//    Console.WriteLine("アイテムを更新中...\n");
//
//    // 最初のElectronicsアイテムを取得して更新
//    var queryDefinition = new QueryDefinition(
//        "SELECT * FROM c WHERE c.category = @category")
//        .WithParameter("@category", "Electronics");
//
//    using FeedIterator<Product> feed = container.GetItemQueryIterator<Product>(queryDefinition);
//
//    if (feed.HasMoreResults)
//    {
//        FeedResponse<Product> response = await feed.ReadNextAsync();
//        Product? productToUpdate = response.FirstOrDefault();
//
//        if (productToUpdate != null)
//        {
//            productToUpdate.Price = productToUpdate.Price - 5000;
//            productToUpdate.Description += " (値下げセール中)";
//
//            await container.ReplaceItemAsync(
//                productToUpdate,
//                productToUpdate.Id,
//                new PartitionKey(productToUpdate.Category));
//
//            Console.WriteLine($"更新完了: {productToUpdate.Name} - 新価格: ¥{productToUpdate.Price:N0}");
//        }
//    }
//
//    Console.WriteLine();
//}
//
//async Task DeleteItemAsync(CosmosClient cosmosClient)
//{
//    Container container = cosmosClient.GetContainer(DatabaseId, ContainerId);
//
//    Console.WriteLine("アイテムを削除中...\n");
//
//    // Booksカテゴリのアイテムを取得して削除
//    var queryDefinition = new QueryDefinition(
//        "SELECT * FROM c WHERE c.category = @category")
//        .WithParameter("@category", "Books");
//
//    using FeedIterator<Product> feed = container.GetItemQueryIterator<Product>(queryDefinition);
//
//    if (feed.HasMoreResults)
//    {
//        FeedResponse<Product> response = await feed.ReadNextAsync();
//        Product? productToDelete = response.FirstOrDefault();
//
//        if (productToDelete != null)
//        {
//            await container.DeleteItemAsync<Product>(
//                productToDelete.Id,
//                new PartitionKey(productToDelete.Category));
//
//            Console.WriteLine($"削除完了: {productToDelete.Name}");
//        }
//    }
//
//    Console.WriteLine();
//}


async Task ListDatabases(string endpointUri, string token)
{
    var method = HttpMethod.Get;

    var resourceType = ResourceType.dbs;
    var resourceLink = $"";
    var requestDateString = DateTime.UtcNow.ToString("r");
    var auth = GenerateMasterKeyAuthorizationSignature(method, resourceType, resourceLink, requestDateString, token);

    httpClient.DefaultRequestHeaders.Clear();
    httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
    httpClient.DefaultRequestHeaders.Add("authorization", auth);
    httpClient.DefaultRequestHeaders.Add("x-ms-date", requestDateString);
    httpClient.DefaultRequestHeaders.Add("x-ms-version", "2018-12-31");

    var requestUri = new Uri($"{endpointUri}/dbs");
    var httpRequest = new HttpRequestMessage { Method = method, RequestUri = requestUri };

    var httpResponse = await httpClient.SendAsync(httpRequest);
    await ReportOutput($"List Databases:", httpResponse);
}


async Task CreateContainer(string endpointUri, string databaseId, string containerId, string partitionKey, DatabaseThoughputMode mode, string token)
{
    var method = HttpMethod.Post;

    var resourceType = ResourceType.colls;
    var resourceLink = $"dbs/{databaseId}";
    var requestDateString = DateTime.UtcNow.ToString("r");
    var auth = GenerateMasterKeyAuthorizationSignature(method, resourceType, resourceLink, requestDateString, token);

    httpClient.DefaultRequestHeaders.Clear();
    httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
    httpClient.DefaultRequestHeaders.Add("authorization", auth);
    httpClient.DefaultRequestHeaders.Add("x-ms-date", requestDateString);
    httpClient.DefaultRequestHeaders.Add("x-ms-version", "2018-12-31");

    if (mode == DatabaseThoughputMode.@fixed)
        httpClient.DefaultRequestHeaders.Add("x-ms-offer-throughput", "400");
    if (mode == DatabaseThoughputMode.autopilot)
        httpClient.DefaultRequestHeaders.Add("x-ms-cosmos-offer-autopilot-settings", "{\"maxThroughput\": 4000}");

    var requestUri = new Uri($"{endpointUri}/{resourceLink}/colls");
    var requestBody = $@"{{
    ""id"":""{containerId}"",
    ""partitionKey"": {{  
    ""paths"": [
      ""/{partitionKey}""  
    ],  
    ""kind"": ""Hash"",
     ""Version"": 2
     }}
     }}";
    Console.WriteLine(requestBody);
    var requestContent = new StringContent(requestBody, System.Text.Encoding.UTF8, "application/json");

    var httpRequest = new HttpRequestMessage { Method = method, Content = requestContent, RequestUri = requestUri };

    var httpResponse = await httpClient.SendAsync(httpRequest);
    await ReportOutput($"Create Container with thoughput mode {mode}:", httpResponse);
}

async Task CreateDocument(string endpointUri, string databaseId, string containerId, string partitionKey, Product item, string token)
{
    var method = HttpMethod.Post;

    var resourceType = ResourceType.docs;
    var resourceLink = $"dbs/{databaseId}/colls/{containerId}";
    var requestDateString = DateTime.UtcNow.ToString("r");
    var auth = GenerateMasterKeyAuthorizationSignature(method, resourceType, resourceLink, requestDateString, token);

    httpClient.DefaultRequestHeaders.Clear();
    httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
    httpClient.DefaultRequestHeaders.Add("authorization", auth);
    httpClient.DefaultRequestHeaders.Add("x-ms-version", "2018-12-31");
    httpClient.DefaultRequestHeaders.Add("x-ms-date", requestDateString);
    httpClient.DefaultRequestHeaders.Add("x-ms-documentdb-is-upsert", "True");
    var parkey = $"[\"{partitionKey}\"]";
    Console.WriteLine("" + parkey);
    httpClient.DefaultRequestHeaders.Add("x-ms-documentdb-partitionkey", parkey);

    var requestUri = new Uri($"{endpointUri}/{resourceLink}/docs");
    var json = Newtonsoft.Json.JsonConvert.SerializeObject(item);
    Console.WriteLine(json);
    var requestContent = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

    var httpRequest = new HttpRequestMessage { Method = method, Content = requestContent, RequestUri = requestUri };

    var httpResponse = await httpClient.SendAsync(httpRequest);
    await ReportOutput("Create Document", httpResponse);
}
async Task ListDocuments(string endpointUri, string databaseId, string containerId, string partitionKey, string token)
{
    var method = HttpMethod.Get;
    var resourceType = ResourceType.docs;
    var resourceLink = $"dbs/{databaseId}/colls/{containerId}";
    var requestDateString = DateTime.UtcNow.ToString("r");
    var auth = GenerateMasterKeyAuthorizationSignature(method, resourceType, resourceLink, requestDateString, token);

    httpClient.DefaultRequestHeaders.Clear();
    httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
    httpClient.DefaultRequestHeaders.Add("authorization", auth);
    httpClient.DefaultRequestHeaders.Add("x-ms-date", requestDateString);
    httpClient.DefaultRequestHeaders.Add("x-ms-version", "2018-12-31");
    httpClient.DefaultRequestHeaders.Add("x-ms-documentdb-partitionkey", $"[\"{partitionKey}\"]");

    var requestUri = new Uri($"{endpointUri}/{resourceLink}/docs");
    var httpRequest = new HttpRequestMessage { Method = method, RequestUri = requestUri };

    var httpResponse = await httpClient.SendAsync(httpRequest);
    await ReportOutput($"List Documents for partitionKey {partitionKey}", httpResponse);
}

string GenerateMasterKeyAuthorizationSignature(HttpMethod verb, ResourceType resourceType, string resourceLink, string date, string key)
{
    var keyType = "aad";
    var tokenVersion = "1.0";
    var payload = $"{verb.ToString().ToLowerInvariant()}\n{resourceType.ToString().ToLowerInvariant()}\n{resourceLink}\n{date.ToLowerInvariant()}\n\n";

    //var hmacSha256 = new System.Security.Cryptography.HMACSHA256 { Key = Convert.FromBase64String(key) };
    //var hmacSha256 = new System.Security.Cryptography.HMACSHA256(System.Text.Encoding.UTF8.GetBytes(key));
    //var hashPayload = hmacSha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(payload));
    //var signature = Convert.ToBase64String(hashPayload);
    var authSet = WebUtility.UrlEncode($"type={keyType}&ver={tokenVersion}&sig={key}");

    return authSet;
}

async Task ReportOutput(string methodName, HttpResponseMessage httpResponse)
{
    var responseContent = await httpResponse.Content.ReadAsStringAsync();
    if (httpResponse.IsSuccessStatusCode)
    {
        Console.WriteLine($"{methodName}: SUCCESS\n    {responseContent}\n\n");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine($"{methodName}: FAILED -> {(int)httpResponse.StatusCode}: {httpResponse.ReasonPhrase}.\n    {responseContent}\n\n");
        Console.ForegroundColor = ConsoleColor.White;
    }
}

public class Product
{
    [Newtonsoft.Json.JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [Newtonsoft.Json.JsonProperty("category")]
    public string Category { get; set; } = string.Empty;

    [Newtonsoft.Json.JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [Newtonsoft.Json.JsonProperty("price")]
    public decimal Price { get; set; }

    [Newtonsoft.Json.JsonProperty("description")]
    public string Description { get; set; } = string.Empty;
}
enum ResourceType
{
    dbs,
    colls,
    docs,
    sprocs,
    pkranges,
}

enum DatabaseThoughputMode
{
    none,
    @fixed,
    autopilot,
}