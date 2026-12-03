using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Stock;
using api.Helpers;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class StockRepository : Interfaces.IStockRepository
    {
        private readonly ApplicationDB_context _context;

        public StockRepository(ApplicationDB_context context)
        {
            _context = context;
        }

        public async Task<Stock> CreateAsync(Stock stock)
        {
            var created = await _context.Stocks
                .FromSqlRaw(
                    "CALL sp_CreateStock({0}, {1}, {2}, {3}, {4}, {5})",
                    stock.Symbol,
                    stock.CompanyName,
                    stock.Purchase,
                    stock.LastDiv,
                    stock.Industry,
                    stock.MarketCap)
                .ToListAsync();

            var result = created.FirstOrDefault();
            if (result != null)
            {
                stock.Id = result.Id;
                return result;
            }

            return stock;
        }

        public async Task<Stock?> DeleteAsync(int id)
        {
            var existing = await GetByIdAsync(id);
            if (existing == null)
            {
                return null;
            }

            await _context.Database.ExecuteSqlRawAsync("CALL sp_DeleteStock({0})", id);
            return existing;
        }

        public async Task<List<Stock>> GetAllAsync(QueryObject query)
        {
            var skipNumber = (query.PageNumber - 1) * query.PageSize;

            return await _context.Stocks
                .FromSqlRaw(
                    "CALL sp_GetStocksFiltered({0}, {1}, {2}, {3}, {4}, {5})",
                    query.Symbol ?? string.Empty,
                    query.CompanyName ?? string.Empty,
                    query.SortBy ?? string.Empty,
                    query.IsDescending,
                    skipNumber,
                    query.PageSize)
                .ToListAsync();
        }

        public async Task<Stock?> GetByIdAsync(int id)
        {
            var stocks = await _context.Stocks
                .FromSqlRaw("CALL sp_GetStockById({0})", id)
                .ToListAsync();

            return stocks.FirstOrDefault();
        }

        public async Task<Stock?> GetBySymbolAsync(string symbol)
        {
            var stocks = await _context.Stocks
                .FromSqlRaw("CALL sp_GetStockBySymbol({0})", symbol)
                .ToListAsync();

            return stocks.FirstOrDefault();
        }

        public async Task<bool> StockExists(int id)
        {
            var existsResult = await _context.Database
                .SqlQueryRaw<bool>("CALL sp_StockExists({0})", id)
                .ToListAsync();

            return existsResult.FirstOrDefault();
        }

        public async Task<Stock?> UpdateAsync(int id, UpdateStockRequestDto stockDto)
        {
            var updated = await _context.Stocks
                .FromSqlRaw(
                    "CALL sp_UpdateStock({0}, {1}, {2}, {3}, {4}, {5}, {6})",
                    id,
                    stockDto.Symbol,
                    stockDto.CompanyName,
                    stockDto.Purchase,
                    stockDto.LastDiv,
                    stockDto.Industry,
                    stockDto.MarketCap)
                .ToListAsync();

            return updated.FirstOrDefault();
        }
    }
}