using CURDUsingQdrantEx.Models;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace CURDUsingQdrantEx.Services
{
    public class QdrantService
    {
        private readonly QdrantClient _client;
        public QdrantService(QdrantClient client)
        {
            _client = client;
        }

        public async Task CreateCollection()
        {
            if (!await _client.CollectionExistsAsync("coursefaq_collection"))
            {
                await _client.CreateCollectionAsync(collectionName: "coursefaq_collection", vectorsConfig: new VectorParams
                {
                    Size = 384,
                    Distance = Distance.Cosine
                });
            }
        }

        public async Task AddFaq(FaqRequest request)
        {

            float[] embedding = Enumerable.Repeat(0.1f, 384).ToArray();

            await _client.UpsertAsync(
                collectionName: "coursefaq_collection",
                points:
                [
                    new PointStruct
                     {
                         Id = request.Id,
                         Vectors = embedding,
                        Payload =
                                     {
                                   ["question"] =request.Question,
                                   ["answer"] =request.Answer
                        }
                   }
                ]);

        }

        public async Task<IReadOnlyList<RetrievedPoint>> GetFaq(ulong id)
        {
            return await _client.RetrieveAsync(collectionName: "coursefaq_collection", ids: [id]);

        }

        public async Task DeleteFaq(ulong id)
        {
            await _client.DeleteAsync(collectionName:
           "coursefaq_collection", ids: [id]);
        }

    }
}