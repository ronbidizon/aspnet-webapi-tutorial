using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Extensions;
using api.Interfaces;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/portfolio")]
    [ApiController]
    public class PortfolioController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IStockRepository _stockRepository;
        private readonly IPortfolioRepository _portfolioRepo;

        public PortfolioController(UserManager<AppUser> userManager, IStockRepository stockRepo, IPortfolioRepository portfolioRepo)
        {
            _userManager = userManager;
            _stockRepository = stockRepo;
            _portfolioRepo = portfolioRepo;
        }

        [HttpGet]
        [Authorize]

        public async Task<ActionResult> GetUserPortfolio()
        {
            var username = User.GetUsername();
            var appUser = await _userManager.FindByNameAsync(username);
            var userPortfolio = await _portfolioRepo.GetUserPortfolio(appUser);
            return Ok(userPortfolio);
            
        }
         
         [HttpPost]
         [Authorize]
        public async Task<ActionResult> AddPortfolio(string symbol)
         {
             var username = User.GetUsername();
             var appUser = await _userManager.FindByNameAsync(username);
             var stock = await _stockRepository.GetBySymbolAsync(symbol);
             
             if (stock == null)
             {
                 return NotFound("Stock not found.");
             }
             
             
             var userPortfolio = await _portfolioRepo.GetUserPortfolio(appUser);
             if (userPortfolio.Any(s => s.Symbol.ToLower() == stock.Symbol.ToLower()))
             {
                 return BadRequest("Stock is already in the portfolio.");
             }
             
             var portfolioModel = new Portfolio
             {
                 AppUserId = appUser.Id,
                 StockId = stock.Id
             };

             await _portfolioRepo.CreateAsync(portfolioModel);

             if(portfolioModel == null)
             {
                 return StatusCode(500, "Failed to add stock to portfolio.");
             }
             
             return Ok("Stock added to portfolio.");
         }

         [HttpDelete]
         [Authorize]
         public async Task<ActionResult> DeletePortfolio(string symbol)
         {
             var username = User.GetUsername();
             var appUser = await _userManager.FindByNameAsync(username);
             var userPortfolio = await _portfolioRepo.GetUserPortfolio(appUser);
             var filteredStocks = userPortfolio.Where(s => s.Symbol.ToLower() == symbol.ToLower()).ToList();
             
             if (filteredStocks.Count == 1)
             {
                 await _portfolioRepo.DeletePortfolio(appUser, symbol);
                 return Ok("Stock removed from portfolio.");
             }
             {
                 return NotFound("Stock not found.");
             }
             
             
         }
    }
}