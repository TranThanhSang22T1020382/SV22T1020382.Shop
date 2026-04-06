using SV22T1020382.Models.Sales;
using SV22T1020382.Shop;
using System.Collections.Generic;

namespace SV22T1020382.Shop
{
    /// <summary>
    /// Lớp cung cấp các tiện ích đến giỏ hàng(giỏ hàng lưu trong session)
    /// </summary>
    public static class ShoppingCartHelper
    {
        /// <summary>
        /// tên biên lưu giỏ hàng trong session
        /// </summary>
        private const string CART_SESSION = "ShoppingCart";

        //lấy giỏ hàng từ session, nếu chưa có thì tạo mới
        public static List<OrderDetailViewInfo> GetShoppingCart()
        {
            var cart = ApplicationContext.GetSessionData<List<OrderDetailViewInfo>>(CART_SESSION);
            if (cart == null)
            {
                cart = new List<OrderDetailViewInfo>();
                ApplicationContext.SetSessionData(CART_SESSION, cart);
            }
            return cart;
        }
        //thêm sản phẩm vào giỏ hàng
        public static void AddItemToCart(OrderDetailViewInfo item)
        {
            var cart = GetShoppingCart();

            //int index = cart.FindIndex(x => x.ProductID == item.ProductID);
            //if (index >= 0)
            //{
            //    //nếu đã có sản phẩm trong giỏ hàng thì tăng số lượng
            //    cart[index].Quantity += item.Quantity;
            //}
            //else
            //    cart.Add(item);
            var existingItem = cart.Find(x => x.ProductID == item.ProductID);
            if (existingItem != null)
            {
                //nếu đã có sản phẩm trong giỏ hàng thì tăng số lượng
                existingItem.Quantity += item.Quantity;
                existingItem.SalePrice = item.SalePrice; //cập nhật giá bán mới nhất
            }
            else
                cart.Add(item);
            ApplicationContext.SetSessionData(CART_SESSION, cart);
        }
        /// <summary>
        /// Lấy thông tin 1 mặt hàng trong giỏ
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        public static OrderDetailViewInfo? GetCartItem(int productId)
        {
            var cart = GetShoppingCart();
            return cart.Find(x => x.ProductID == productId);
        }
        //Update số lượng, đơn giá sản phẩm trong giỏ hàng
        public static void UpdateItemInCart(int productId, int quantity, decimal salePrice)
        {
            var cart = GetShoppingCart();
            var existingItem = cart.Find(x => x.ProductID == productId);
            if (existingItem != null)
            {
                existingItem.Quantity = quantity;
                existingItem.SalePrice = salePrice;
                ApplicationContext.SetSessionData(CART_SESSION, cart);
            }
        }
        //xóa sản phẩm khỏi giỏ hàng
        public static void RemoveItemFromCart(int productId)
        {
            var cart = GetShoppingCart();
            cart.RemoveAll(x => x.ProductID == productId);
            ApplicationContext.SetSessionData(CART_SESSION, cart);
        }
        //xóa toàn bộ giỏ hàng
        public static void ClearCart()
        {
            ApplicationContext.SetSessionData(CART_SESSION, null);
        }
    }
}
