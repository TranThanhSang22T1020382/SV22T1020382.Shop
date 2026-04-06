using Dapper;
using SV22T1020382.DataLayers.Interfaces;
using SV22T1020382.Models.DataDictionary;

namespace SV22T1020382.DataLayers.SQLServer
{
    public class ProvinceRepository : BaseRepository, IDataDictionaryRepository<Province>
    {
        public ProvinceRepository(string connectionString) : base(connectionString)
        {
        }

        public async Task<List<Province>> ListAsync()
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            var data = await connection.QueryAsync<Province>(
                "SELECT * FROM Provinces ORDER BY ProvinceName");

            return data.ToList();
        }
    }
}