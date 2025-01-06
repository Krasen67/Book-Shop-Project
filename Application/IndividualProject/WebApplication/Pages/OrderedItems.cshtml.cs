using DataAccessLayer;
using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using LogicLayer.Managers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Security.Claims;

namespace WebApplication.Pages
{
    [Authorize(Roles = "User")]
    public class OrderedItemsModel : PageModel
    {
        private readonly Cart _cartManager;
        private readonly OrderManager _orderManager;
        private readonly UserManager  _userManager;
        private readonly ProductManager _productManager;

        public List<CartItem> CartItems { get; set; }


        [BindProperty]
        public string address {  get; set; }    
        
        public OrderedItemsModel(Cart cartManager,OrderManager orderManager,UserManager userManager,ProductManager productManager)
        {
            CartItems = new List<CartItem>();
            _cartManager = cartManager;
            _orderManager = orderManager;
            _userManager = userManager;
            _productManager = productManager;
        }
        public void OnGet()
        {
            FillList();
            CheckUserAddress();
        }
        public IActionResult OnPostPlaceOrder()
        {
            FillList();
            if (CartItems.Count == 0)
            {
                ViewData["BackendError"] = "You dont have any items in the cart.";
                return Page();
            }

                var userIdClaim = User.FindFirstValue("ID");
                int userID = int.Parse(userIdClaim);
                
                User currentUser=_userManager.GetUserById(userID);
            if (string.IsNullOrEmpty(address))
            {
                ViewData["BackendError"] = "You cant order without an address!";
                return Page();
            }

            User userWithUpdatedAddress = new User(userID,currentUser.GetUsername(), currentUser.GetEmail(), currentUser.GetPassword(), address, currentUser.GetStatus());
            _userManager.InsertUserAddress(userWithUpdatedAddress);

                Order order = new Order(currentUser, CartItems, address,DateTime.Now);

            foreach (var item in CartItems)
            {
                int newQuantity = item.GetProduct().GetQuantity() - item.GetQuantity();
                if (newQuantity < 0)
                {
                    ViewData["BackendError"] = $"Not enough in stock of {item.GetProduct().GetTitle()}";
                    return Page();
                }
                else
                {
                    if (item.GetProduct() is Book)
                    {
                        Book book = (Book)item.GetProduct();
                        Book bookWithUpdatedQuantity = new Book(book.GetPages(), book.GetCover().ToString(), book.GetId(),
                            book.GetTitle(), book.GetAuthor(), book.GetDescription(), book.GetAvailiabilityAsString(), book.GetPrice(), book.GetGenre().ToString(), newQuantity,book.GetImageFilePath(),book.GetStatus());
                        _productManager.EditProductQuantity(bookWithUpdatedQuantity);
                    }
                    else if (item.GetProduct() is AudioBook)
                    {
                        AudioBook audioBook = (AudioBook)item.GetProduct();
                        AudioBook audioBookWithUpdatedQuantity = new AudioBook(audioBook.GetNarrator(), audioBook.GetDuration(), audioBook.GetId(),
                            audioBook.GetTitle(), audioBook.GetAuthor(), audioBook.GetDescription(), audioBook.GetAvailiabilityAsString(), audioBook.GetPrice(), audioBook.GetGenre().ToString(), newQuantity, audioBook.GetImageFilePath(), audioBook.GetStatus());
                        _productManager.EditProductQuantity(audioBookWithUpdatedQuantity);
                    }
                }
            }
                
                
            _orderManager.InsertOrder(order);

            foreach (CartItem product in CartItems)
            {
                _cartManager.DeleteProductFromCart(currentUser, product.GetProduct());
            }

            return RedirectToPage("OrderIsComing");
        }
        private void FillList()
        {
            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            CartItems = _cartManager.GetProductsByUserId(userID);

        }
        private IActionResult CheckUserAddress()
        {
            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            User user=_userManager.GetUserById(userID);

            if (string.IsNullOrEmpty(user.GetAddress()))
            {
                ViewData["BackendError"] = "Enter an address for the delivery.";
                return Page();
            }
            else
            {
                address = user.GetAddress();
            }

            return Page();
        }
    }
}
