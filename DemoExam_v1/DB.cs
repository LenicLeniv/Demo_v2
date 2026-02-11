using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoExam_v1
{
    internal class DB
    {
        public string connectionString = "Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=DemoExam_v1";

        public bool ValidateUser(string username, string password)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM users WHERE user_login = @username AND user_password = @password";
                using (var command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("username", username);
                    command.Parameters.AddWithValue("password", password);
                    int userCount = Convert.ToInt32(command.ExecuteScalar());
                    return userCount > 0;

                }
            }

        }

        public List<Product> GetProducts()
        {
            var products = new List<Product>();

            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                var command = new NpgsqlCommand("select pp.id_product, pn.product_name, pc.name_product_category, pp.description_product, pr.name_producer, s.name_supplier, pp.price_product, pp.quantity_product, pp.discount_product, pp.photo_product, pp.article_product from product pp join product_name pn ON pp.fk_product_name =  pn.id_product_name join supplier s ON pp.fk_supplier = s.id_supplier join producer pr ON pp.fk_producer = pr.id_producer join product_category pc ON pp.fk_product_category = pc.id_product_category order by id_product asc", connection);
                var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        id = reader.GetInt32(0),
                        name = reader.GetString(1),
                        category = reader.GetString(2),
                        description = reader.IsDBNull(3) ? "Без описания" : reader.GetString(3),
                        producer = reader.GetString(4),
                        supplier = reader.GetString(5),
                        price = reader.GetInt32(6),
                        quantity = reader.GetInt32(7),
                        sale = reader.GetInt32(8),
                        photo = reader.IsDBNull(9) ? "null" : reader.GetString(9),
                        article = reader.GetString(10)
                    });

                }

                return products;

            }

        }
        public List<Order> GetOrders()
        {
            var orders = new List<Order>();

            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                var command = new NpgsqlCommand("select o.id_order, oi.fk_article_product, pa.pickup_address, os.name_order_status,o.date_order, o.date_delivery  from \"order\" o join order_items oi on o.id_order = oi.fk_order join order_status os on o.fk_order_status = os.id_order_status join pickup_address pa on o.fk_pickup_address = pa.pickup_id", connection);

                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    orders.Add(new Order
                    {
                        Id = reader.GetInt32(0),
                        Article = reader.GetString(1),
                        Pickup = reader.GetString(2),
                        Status = reader.GetString(3),
                        DateOrder = reader.GetFieldValue<DateTime>(4).ToString("yyyy-MM-dd"),
                        DateDelivery = reader.GetFieldValue<DateTime>(5).ToString("yyyy-MM-dd")
                    });
                }
                return orders;
            }
        }

        public Order GetOrderWithItems(int orderId)
        {
            Order order = null;

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(@"SELECT  o.id_order, o.date_order, o.date_delivery, o.fk_pickup_address, o.fk_userz, o.fk_order_status, oi.fk_article_product, oi.quantity_items FROM ""order"" o LEFT JOIN order_items oi ON o.id_order = oi.fk_order WHERE o.id_order = @orderId ORDER BY oi.id_order_items ASC LIMIT 1", conn)) 
                {
                    cmd.Parameters.AddWithValue("@orderId", orderId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            order = new Order
                            {
                                Id = reader.GetInt32(0),
                                DateOrder = reader.GetString(1),
                                DateDelivery = reader.GetString(2),
                                Pickup = reader.GetString(3),
                                User = reader.GetString(4),
                                Status = reader.GetString(5),
                                Article = reader.IsDBNull(6) ? null : reader.GetString(6),
                                Quantity = reader.IsDBNull(6) ? 0 : reader.GetInt32(7) // если нет позиции — 0
                            };
                        }
                    }
                }
            }

            return order;
        }

        //Ниже тонна листов для комбо боксов, чтобы не плодить кучу классов для каждой таблицы
        public List<Category> GetProductCategories()
        {
            var categories = new List<Category>();
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                var command = new NpgsqlCommand("SELECT id_product_category, name_product_category FROM product_category", conn);

                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    categories.Add(new Category
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1)
                    });
                }
            }
            return categories;
        }

        public List<Supplier> GetSuppliers()
        {
            var suppliers = new List<Supplier>();
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                var command = new NpgsqlCommand("select id_supplier, name_supplier from supplier", connection);

                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    suppliers.Add(new Supplier
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1)
                    });
                }
            }
            return suppliers;
        }

        public List<Producer> GetProducers()
        {
            var producers = new List<Producer>();
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                var command = new NpgsqlCommand("select id_producer, name_producer from producer", connection);

                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    producers.Add(new Producer
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1)
                    });
                }
            }
            return producers;
        }

        public List<Status> GetStatuses()
        {
            var statuses = new List<Status>();
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                var command = new NpgsqlCommand("select id_order_status, name_order_status from order_status", connection);

                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    statuses.Add(new Status
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1)
                    });
                }
            }
            return statuses;
        }

        public List<Pickup> GetPickups()
        {
            var pickups = new List<Pickup>();
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                var command = new NpgsqlCommand("select pickup_id, pickup_address from pickup_address", connection);

                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    pickups.Add(new Pickup
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1)
                    });
                }
            }
            return pickups;
        }

        public List<Users> GetUsers()
        {
            var users = new List<Users>();
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                var command = new NpgsqlCommand("select user_id, user_name, fk_user_role from users", connection);

                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    users.Add(new Users
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Role = reader.GetInt32(2)
                        
                    });
                }
            }
            return users;
        }
        public List<orderArticle> GetOrderArticles()
        {
            var articles = new List<orderArticle>();
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                var command = new NpgsqlCommand("select id_product, article_product from product", connection);

                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    articles.Add(new orderArticle
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1)
                    });
                }
            }
            return articles;
        }
        //Выше листы заканчиваются к счастью.
        //Ниже методы для добавления, редактирования и удаления товаров 
        public int GetProductNameId(string name)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                var cmdCheck = new NpgsqlCommand(
                   "SELECT id_product_name FROM product_name WHERE product_name = @name", connection);
                cmdCheck.Parameters.AddWithValue("@name", name);

                var result = cmdCheck.ExecuteScalar();
                if (result != null)
                    return (int)result;

                // Если нет - создаём новое название
                var commandInsert = new NpgsqlCommand(
                   "INSERT INTO product_name (product_name) VALUES (@name) RETURNING id_product_name", connection);
                commandInsert.Parameters.AddWithValue("@name", name);

                return (int)commandInsert.ExecuteScalar();
            }
        }

        
        public void AddProduct(string article, int productNameId, int categoryId, int supplierId, int producerId, int price, int quantity, int sale, string desc,string photo)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                var command = new NpgsqlCommand(
                   @"INSERT INTO product(article_product, fk_product_name, fk_product_category, fk_supplier, fk_producer, price_product, quantity_product, discount_product, description_product, photo_product) VALUES(@article_product,@productNameId, @categoryId, @supplierId, @producerId, @price, @quantity, @sale, @desc, @photo)", connection);

                command.Parameters.AddWithValue("@article_product", article);
                command.Parameters.AddWithValue("@productNameId", productNameId);
                command.Parameters.AddWithValue("@categoryId", categoryId);
                command.Parameters.AddWithValue("@supplierId", supplierId);
                command.Parameters.AddWithValue("@producerId", producerId);
                command.Parameters.AddWithValue("@price", price);
                command.Parameters.AddWithValue("@quantity", quantity);
                command.Parameters.AddWithValue("@sale", sale);
                command.Parameters.AddWithValue("@desc", desc);
                command.Parameters.AddWithValue("@photo",
                    string.IsNullOrEmpty(photo) ? (object)DBNull.Value : photo);

                command.ExecuteNonQuery();
            }
        }
        public void UpdateProduct(string article,int productId,int productNameId,int categoryId,int supplierId,int producerId,int price,int quantity,int sale,string desc,string photo)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                using (var command = new NpgsqlCommand(@"UPDATE product SET article_product = @article, fk_product_name = @productNameId, fk_product_category = @categoryId, fk_supplier = @supplierId, fk_producer = @producerId, price_product = @price, quantity_product = @quantity,discount_product = @sale, description_product = @desc, photo_product = @photo WHERE id_product = @productId", conn))
                {
                    command.Parameters.AddWithValue("@article", article);
                    command.Parameters.AddWithValue("@productId", productId);
                    command.Parameters.AddWithValue("@productNameId", productNameId);
                    command.Parameters.AddWithValue("@categoryId", categoryId);
                    command.Parameters.AddWithValue("@supplierId", supplierId);
                    command.Parameters.AddWithValue("@producerId", producerId);
                    command.Parameters.AddWithValue("@price", price);
                    command.Parameters.AddWithValue("@quantity", quantity);
                    command.Parameters.AddWithValue("@sale", sale);
                    command.Parameters.AddWithValue("@desc", desc);
                    command.Parameters.AddWithValue("@photo",
                        string.IsNullOrEmpty(photo) ? (object)DBNull.Value : photo);

                    command.ExecuteNonQuery();
                }
            }
        }
        public void DeleteProduct(int productId)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                var command = new NpgsqlCommand("DELETE FROM product WHERE id_product = @productId", connection);
                command.Parameters.AddWithValue("@productId", productId);
                command.ExecuteNonQuery();
            }

        }
        //Далее идут мученики с заказами. Тяжко. Очень 
        public int AddOrder(DateTime dateOrder, DateTime dateDelivery, int pickup, int user, int status, List<orderItems> items)
        {
            int orderId;

            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                try
                {
                        var command = new NpgsqlCommand("insert into \"order\"(date_order,date_delivery, fk_pickup_address, fk_userz, fk_order_status) values (@date_order, @date_delivery, @fk_pickup_address, @fk_userz, @fk_order_status) returning id_order", connection, transaction);
                        command.Parameters.AddWithValue("@date_order", dateOrder.Date);
                        command.Parameters.AddWithValue("@date_delivery", dateDelivery.Date);
                        command.Parameters.AddWithValue("@fk_pickup_address", pickup);
                        command.Parameters.AddWithValue("@fk_userz", user);
                        command.Parameters.AddWithValue("@fk_order_status", status);
                        orderId = (int)command.ExecuteScalar();

                        foreach (var item in items)
                        {
                            using (var commandItems = new NpgsqlCommand("insert into order_items(fk_order, fk_article_product, quantity_items) values (@fk_order, @fk_article_product, @quantity_items)", connection, transaction))
                            {
                                commandItems.Parameters.AddWithValue("@fk_order", orderId);
                                commandItems.Parameters.AddWithValue("@fk_article_product", item.Article);
                                commandItems.Parameters.AddWithValue("@quantity_items", item.Quantity);
                                commandItems.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                        return orderId;

                }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }

            }
        }

        public void EditOrder(int orderId, DateTime dateOrder, DateTime dateDelivery, int pickup, int user, int status, List<orderItems> items)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (var commandUpdate = new NpgsqlCommand(@"UPDATE ""order""  SET  date_order = @dateOrder, date_delivery = @dateDelivery, fk_pickup_address = @pickup, fk_userz = @user, fk_order_status = @status WHERE id_order = @orderId", connection, transaction))
                        {
                            commandUpdate.Parameters.AddWithValue("@dateOrder", dateOrder.Date);
                            commandUpdate.Parameters.AddWithValue("@dateDelivery", dateDelivery.Date);
                            commandUpdate.Parameters.AddWithValue("@pickup", pickup);
                            commandUpdate.Parameters.AddWithValue("@user", user);
                            commandUpdate.Parameters.AddWithValue("@status", status);
                            commandUpdate.Parameters.AddWithValue("@orderId", orderId);

                            int rowsAffected = commandUpdate.ExecuteNonQuery();
                            if (rowsAffected == 0)
                            {
                                throw new Exception($"Заказ с ID {orderId} не найден");
                            }

                            using (var commandDelete = new NpgsqlCommand("DELETE FROM order_items WHERE fk_order = @orderId",connection, transaction))
                            {
                                commandDelete.Parameters.AddWithValue("@orderId", orderId);
                                commandDelete.ExecuteNonQuery();
                            }

                            foreach (var item in items)
                            {
                                using (var commandInsert = new NpgsqlCommand(@"INSERT INTO order_items (fk_order, fk_article_product, quantity_items) VALUES (@fk_order, @article, @quantity)",connection, transaction))
                                {
                                    commandInsert.Parameters.AddWithValue("@fk_order", orderId);
                                    commandInsert.Parameters.AddWithValue("@article", item.Article);
                                    commandInsert.Parameters.AddWithValue("@quantity", item.Quantity);
                                    commandInsert.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                        }
                    }
                    catch
                    {
                        transaction.Rollback(); 
                        throw;
                    }
                }
            }
        }
        public void DeleteOrder(int orderId)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (var commandItems = new NpgsqlCommand("DELETE FROM order_items WHERE fk_order = @orderId", connection, transaction))
                        {
                            commandItems.Parameters.AddWithValue("@orderId", orderId);
                            commandItems.ExecuteNonQuery();
                        }

                        using (var command = new NpgsqlCommand("DELETE FROM \"order\" WHERE id_order = @orderId", connection, transaction))
                        {
                            command.Parameters.AddWithValue("@orderId", orderId);
                            int rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                throw new Exception("Заказ не найден для удаления.");
                            }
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