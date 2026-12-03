using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class PortfolioRepository : IPortfolioRepository
    {
        private readonly ApplicationDB_context _context;

        public PortfolioRepository(ApplicationDB_context context)
        {
            _context = context;
        }

        public async Task<Portfolio> CreateAsync(Portfolio portfolio)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "CALL sp_AddPortfolio({0}, {1})",
                portfolio.AppUserId,
                portfolio.StockId);

            return portfolio;
        }

        public async Task<Portfolio?> DeletePortfolio(AppUser user, string symbol)
        {
            var portfolio = await _context.Portfolios
                .Include(p => p.Stock)
                .FirstOrDefaultAsync(p => p.AppUserId == user.Id && p.Stock.Symbol.ToLower() == symbol.ToLower());

            if (portfolio == null)
            {
                return null;
            }

            await _context.Database.ExecuteSqlRawAsync(
                "CALL sp_DeletePortfolio({0}, {1})",
                user.Id,
                portfolio.StockId);

            return portfolio;
        }

        public async Task<List<Stock>> GetUserPortfolio(AppUser user)
        {
            return await _context.Stocks
                .FromSqlRaw("CALL sp_GetUserPortfolio({0})", user.Id)
                .ToListAsync();
        }
    }
}