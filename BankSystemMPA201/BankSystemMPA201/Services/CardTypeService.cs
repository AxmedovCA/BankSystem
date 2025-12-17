using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure;
using BankSystemMPA201.Models;
using Microsoft.Data.SqlClient;

namespace BankSystemMPA201.Services
{
    public class CardTypeService
    {
        public string Create(string name)
        {
            using SqlConnection _connection = new SqlConnection(ConnectionStrings.ConnectionString);
            var queryForInsert = "insert into CardTypes values(@name)";
            SqlCommand insertCommand = new SqlCommand(queryForInsert, _connection);
            insertCommand.Parameters.AddWithValue("@name",name);
            _connection.Open();
            var insertResult = insertCommand.ExecuteNonQuery();
            if (insertResult > 0)
            {
                return "Card type added";
            }
            else 
            {
                return "Fail";
            }
        }
        public string Delete(int id) 
        {
            using SqlConnection _connection = new SqlConnection(ConnectionStrings.ConnectionString);
            var queryForDelete = "delete from CardTypes where id = @id";
            SqlCommand deleteCommand = new SqlCommand(queryForDelete, _connection);
            deleteCommand.Parameters.AddWithValue("@id", id);
            _connection.Open();
            var deleteResult = deleteCommand.ExecuteNonQuery();
            if (deleteResult > 0)
            {
                return "Cart type deleted";
            }
            else
            {
                return "Fail";
            }

        }
        public string Update(int id, string name)
        {
            using SqlConnection _connection = new SqlConnection(ConnectionStrings.ConnectionString);
            var queryForUpdate = "update CardTypes set CardName = @name where Id = @id";
            SqlCommand updateCommand = new SqlCommand(queryForUpdate, _connection);
            updateCommand.Parameters.AddWithValue("@id", id);
            updateCommand.Parameters.AddWithValue("@name", name);
            
            _connection.Open();
            var deleteResult = updateCommand.ExecuteNonQuery();
            if (deleteResult > 0)
            {
                return "Cart type update";
            }
            else
            {
                return "Fail";
            }
        }
        public List<CartType> GetAll(int page,int size) 
        {
            using SqlConnection _connection = new SqlConnection(ConnectionStrings.ConnectionString);
            var queryForGetAll = "select *from CardTypes order by Id offset(@page-1)*@size rows fetch next @size rows only";
            SqlCommand commandForGetAll = new SqlCommand(queryForGetAll,_connection);
            commandForGetAll.Parameters.AddWithValue("@page", page);
            commandForGetAll.Parameters.AddWithValue("@size", size);
            var adapter = new SqlDataAdapter(commandForGetAll);
            DataSet data = new DataSet();
            adapter.Fill(data);
            var types = new List<CartType>();   
            foreach (DataRow item in data.Tables[0].Rows) 
            {
                var type = new CartType()
                {
                    Id = (int)item["Id"],
                    Name = item["CardName"].ToString()
                };
                types.Add(type);
            }
            return types;
        }
        public CartType GetById(int id)
        {

            using SqlConnection _connection = new SqlConnection(ConnectionStrings.ConnectionString);
            var queryForGetById = "select from CardTypes where @id = id";
            SqlCommand commandForGetById = new SqlCommand(queryForGetById,_connection);
            commandForGetById.Parameters.AddWithValue("@id", id);
            _connection.Open();
            var rows = commandForGetById.ExecuteReader();
            rows.Read();
            var type = new CartType()
            {
                Id = (int)rows["Id"],
                Name = rows["CardName"].ToString()
            };
            return type;    
            

            


        }
    }

}
