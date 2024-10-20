using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace WebApplication.Pages
{
    public class ProductPageModel : PageModel
    {
        public Product product { get; set; }
        public Book book { get; set; }
        public void OnGet(int id)
        {
            GetBook(id);
        }
        public IActionResult OnPostBuyBtn(int id)
        {
            GetBook(id);
            CartDBManager cartDBManager = new CartDBManager();
            CartManager cartManager = new CartManager(cartDBManager);

            //int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            //if (userID != -1)
            //{
            //    BoardGameRecommender boardGameRecommender = new BoardGameRecommender(new BoardGameDBManager(), new UserDBManager(), new GameDBManager());
            //    boardGameRecommender.AddRecommendedGames(userID);
            //    board_games = boardGameRecommender.GetRecommendedGames();
            //}

            cartManager.InsertToCart(userID, id);

            return Page();
        }
        private void GetBook(int id)
        {
            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);

            product = productManager.GetProductById(id);

            book = (Book)product;
        }

    }
}
