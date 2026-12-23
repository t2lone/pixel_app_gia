using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PixelApp.Models;

namespace PixelApp.Data
{
    public static class Repository
    {
        public static User Authenticate(string login, string password)
        {
            string sql = @"SELECT u.user_id, u.full_name, u.login, u.password, r.role_name
                           FROM users u
                           INNER JOIN roles r ON r.role_id = u.role_id
                           WHERE u.login = @login AND u.password = @password";
            DataTable table = DbHelper.ExecuteQuery(sql,
                new SqlParameter("@login", login),
                new SqlParameter("@password", password));
            if (table.Rows.Count == 0)
            {
                return null;
            }
            DataRow row = table.Rows[0];
            User user = new User();
            user.UserId = Convert.ToInt32(row["user_id"]);
            user.FullName = row["full_name"].ToString();
            user.Login = row["login"].ToString();
            user.Password = row["password"].ToString();
            user.RoleName = row["role_name"].ToString();
            return user;
        }

        public static List<Product> GetProducts()
        {
            string sql = @"SELECT p.product_id, p.product_article, p.product_name, p.description,
                                  p.category_id, c.category_name,
                                  p.manufacturer_id, m.manufacturer_name,
                                  p.supplier_id, s.supplier_name,
                                  p.unit_id, u.unit_name,
                                  p.price, p.stock_quantity, p.discount_percent, p.photo_path
                           FROM products p
                           INNER JOIN categories c ON c.category_id = p.category_id
                           INNER JOIN manufacturers m ON m.manufacturer_id = p.manufacturer_id
                           INNER JOIN suppliers s ON s.supplier_id = p.supplier_id
                           INNER JOIN units u ON u.unit_id = p.unit_id
                           ORDER BY p.product_id";
            DataTable table = DbHelper.ExecuteQuery(sql);
            List<Product> list = new List<Product>();
            foreach (DataRow row in table.Rows)
            {
                Product product = new Product();
                product.ProductId = Convert.ToInt32(row["product_id"]);
                product.ProductArticle = row["product_article"].ToString();
                product.ProductName = row["product_name"].ToString();
                product.Description = row["description"] == DBNull.Value ? string.Empty : row["description"].ToString();
                product.CategoryId = Convert.ToInt32(row["category_id"]);
                product.CategoryName = row["category_name"].ToString();
                product.ManufacturerId = Convert.ToInt32(row["manufacturer_id"]);
                product.ManufacturerName = row["manufacturer_name"].ToString();
                product.SupplierId = Convert.ToInt32(row["supplier_id"]);
                product.SupplierName = row["supplier_name"].ToString();
                product.UnitId = Convert.ToInt32(row["unit_id"]);
                product.UnitName = row["unit_name"].ToString();
                product.Price = Convert.ToDecimal(row["price"]);
                product.StockQuantity = Convert.ToInt32(row["stock_quantity"]);
                product.DiscountPercent = row["discount_percent"] == DBNull.Value ? 0 : Convert.ToDecimal(row["discount_percent"]);
                product.PhotoPath = row["photo_path"] == DBNull.Value ? string.Empty : row["photo_path"].ToString();
                list.Add(product);
            }
            return list;
        }

        public static List<LookupItem> GetLookup(string tableName, string idColumn, string nameColumn)
        {
            string sql = "SELECT " + idColumn + ", " + nameColumn + " FROM " + tableName + " ORDER BY " + nameColumn;
            DataTable table = DbHelper.ExecuteQuery(sql);
            List<LookupItem> list = new List<LookupItem>();
            foreach (DataRow row in table.Rows)
            {
                LookupItem item = new LookupItem();
                item.Id = Convert.ToInt32(row[0]);
                item.Name = row[1].ToString();
                list.Add(item);
            }
            return list;
        }

        public static int GetNextProductId()
        {
            object result = DbHelper.ExecuteScalar("SELECT ISNULL(MAX(product_id), 0) + 1 FROM products");
            return Convert.ToInt32(result);
        }

        public static bool ProductArticleExists(string article, int excludeProductId)
        {
            string sql = "SELECT COUNT(*) FROM products WHERE product_article = @article AND product_id <> @id";
            object result = DbHelper.ExecuteScalar(sql,
                new SqlParameter("@article", article),
                new SqlParameter("@id", excludeProductId));
            return Convert.ToInt32(result) > 0;
        }

        public static void InsertProduct(Product product)
        {
            string sql = @"INSERT INTO products
                           (product_id, product_article, product_name, description, category_id, manufacturer_id, supplier_id, unit_id, price, stock_quantity, discount_percent, photo_path)
                           VALUES
                           (@id, @article, @name, @description, @categoryId, @manufacturerId, @supplierId, @unitId, @price, @stock, @discount, @photo)";
            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@id", product.ProductId),
                new SqlParameter("@article", product.ProductArticle),
                new SqlParameter("@name", product.ProductName),
                new SqlParameter("@description", (object)product.Description ?? DBNull.Value),
                new SqlParameter("@categoryId", product.CategoryId),
                new SqlParameter("@manufacturerId", product.ManufacturerId),
                new SqlParameter("@supplierId", product.SupplierId),
                new SqlParameter("@unitId", product.UnitId),
                new SqlParameter("@price", product.Price),
                new SqlParameter("@stock", product.StockQuantity),
                new SqlParameter("@discount", product.DiscountPercent),
                new SqlParameter("@photo", string.IsNullOrWhiteSpace(product.PhotoPath) ? (object)DBNull.Value : product.PhotoPath));
        }

        public static void UpdateProduct(Product product)
        {
            string sql = @"UPDATE products SET
                           product_name = @name,
                           description = @description,
                           category_id = @categoryId,
                           manufacturer_id = @manufacturerId,
                           supplier_id = @supplierId,
                           unit_id = @unitId,
                           price = @price,
                           stock_quantity = @stock,
                           discount_percent = @discount,
                           photo_path = @photo
                           WHERE product_id = @id";
            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@name", product.ProductName),
                new SqlParameter("@description", (object)product.Description ?? DBNull.Value),
                new SqlParameter("@categoryId", product.CategoryId),
                new SqlParameter("@manufacturerId", product.ManufacturerId),
                new SqlParameter("@supplierId", product.SupplierId),
                new SqlParameter("@unitId", product.UnitId),
                new SqlParameter("@price", product.Price),
                new SqlParameter("@stock", product.StockQuantity),
                new SqlParameter("@discount", product.DiscountPercent),
                new SqlParameter("@photo", string.IsNullOrWhiteSpace(product.PhotoPath) ? (object)DBNull.Value : product.PhotoPath),
                new SqlParameter("@id", product.ProductId));
        }

        public static bool ProductUsedInOrders(int productId)
        {
            object result = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM order_items WHERE product_id = @id", new SqlParameter("@id", productId));
            return Convert.ToInt32(result) > 0;
        }

        public static bool IsPhotoUsedByOtherProduct(string photoPath, int excludeProductId)
        {
            if (string.IsNullOrWhiteSpace(photoPath))
            {
                return false;
            }
            string sql = "SELECT COUNT(*) FROM products WHERE photo_path = @photo AND product_id <> @id";
            object result = DbHelper.ExecuteScalar(sql,
                new SqlParameter("@photo", photoPath),
                new SqlParameter("@id", excludeProductId));
            return Convert.ToInt32(result) > 0;
        }

        public static void DeleteProduct(int productId)
        {
            DbHelper.ExecuteNonQuery("DELETE FROM products WHERE product_id = @id", new SqlParameter("@id", productId));
        }

        public static List<Order> GetOrders()
        {
            string sql = @"SELECT o.order_id, o.order_article, o.status_id, s.status_name,
                                  o.pickup_point_id, p.pickup_address, o.order_date, o.delivery_date
                           FROM orders o
                           INNER JOIN order_statuses s ON s.status_id = o.status_id
                           INNER JOIN pickup_points p ON p.pickup_point_id = o.pickup_point_id
                           ORDER BY o.order_date DESC, o.order_id DESC";
            DataTable table = DbHelper.ExecuteQuery(sql);
            List<Order> list = new List<Order>();
            foreach (DataRow row in table.Rows)
            {
                Order order = new Order();
                order.OrderId = Convert.ToInt32(row["order_id"]);
                order.OrderArticle = row["order_article"].ToString();
                order.StatusId = Convert.ToInt32(row["status_id"]);
                order.StatusName = row["status_name"].ToString();
                order.PickupPointId = Convert.ToInt32(row["pickup_point_id"]);
                order.PickupAddress = row["pickup_address"].ToString();
                order.OrderDate = Convert.ToDateTime(row["order_date"]);
                order.DeliveryDate = Convert.ToDateTime(row["delivery_date"]);
                list.Add(order);
            }
            return list;
        }

        public static List<LookupItem> GetStatuses()
        {
            return GetLookup("order_statuses", "status_id", "status_name");
        }

        public static List<LookupItem> GetPickupPoints()
        {
            return GetLookup("pickup_points", "pickup_point_id", "pickup_address");
        }

        public static int GetNextOrderId()
        {
            object result = DbHelper.ExecuteScalar("SELECT ISNULL(MAX(order_id), 0) + 1 FROM orders");
            return Convert.ToInt32(result);
        }

        public static bool OrderArticleExists(string article, int excludeOrderId)
        {
            string sql = "SELECT COUNT(*) FROM orders WHERE order_article = @article AND order_id <> @id";
            object result = DbHelper.ExecuteScalar(sql,
                new SqlParameter("@article", article),
                new SqlParameter("@id", excludeOrderId));
            return Convert.ToInt32(result) > 0;
        }

        public static int EnsurePickupPoint(string address)
        {
            string findSql = "SELECT pickup_point_id FROM pickup_points WHERE pickup_address = @address";
            object found = DbHelper.ExecuteScalar(findSql, new SqlParameter("@address", address));
            if (found != null && found != DBNull.Value)
            {
                return Convert.ToInt32(found);
            }
            object nextObj = DbHelper.ExecuteScalar("SELECT ISNULL(MAX(pickup_point_id), 0) + 1 FROM pickup_points");
            int nextId = Convert.ToInt32(nextObj);
            string insertSql = "INSERT INTO pickup_points (pickup_point_id, pickup_address) VALUES (@id, @address)";
            DbHelper.ExecuteNonQuery(insertSql,
                new SqlParameter("@id", nextId),
                new SqlParameter("@address", address));
            return nextId;
        }

        public static void InsertOrder(Order order)
        {
            string sql = @"INSERT INTO orders (order_id, order_article, status_id, pickup_point_id, order_date, delivery_date)
                           VALUES (@id, @article, @statusId, @pickupId, @orderDate, @deliveryDate)";
            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@id", order.OrderId),
                new SqlParameter("@article", order.OrderArticle),
                new SqlParameter("@statusId", order.StatusId),
                new SqlParameter("@pickupId", order.PickupPointId),
                new SqlParameter("@orderDate", order.OrderDate.Date),
                new SqlParameter("@deliveryDate", order.DeliveryDate.Date));
        }

        public static void UpdateOrder(Order order)
        {
            string sql = @"UPDATE orders SET
                           order_article = @article,
                           status_id = @statusId,
                           pickup_point_id = @pickupId,
                           order_date = @orderDate,
                           delivery_date = @deliveryDate
                           WHERE order_id = @id";
            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@article", order.OrderArticle),
                new SqlParameter("@statusId", order.StatusId),
                new SqlParameter("@pickupId", order.PickupPointId),
                new SqlParameter("@orderDate", order.OrderDate.Date),
                new SqlParameter("@deliveryDate", order.DeliveryDate.Date),
                new SqlParameter("@id", order.OrderId));
        }

        public static void DeleteOrder(int orderId)
        {
            using (SqlConnection connection = DbHelper.CreateConnection())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand deleteItems = new SqlCommand("DELETE FROM order_items WHERE order_id = @id", connection, transaction))
                        {
                            deleteItems.Parameters.AddWithValue("@id", orderId);
                            deleteItems.ExecuteNonQuery();
                        }
                        using (SqlCommand deleteOrder = new SqlCommand("DELETE FROM orders WHERE order_id = @id", connection, transaction))
                        {
                            deleteOrder.Parameters.AddWithValue("@id", orderId);
                            deleteOrder.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
