using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Entities;
using Microsoft.Data.Sqlite;

namespace DAL
{
    public static class ServiceDAL
    {


        public async static Task<bool> add(ServiceModel md)
        {
            using var con = DBHelper.GetSqliteConnection();
            await con.OpenAsync();


            string CreatTable = @"CREATE TABLE IF NOT EXISTS SERVICE
             (ID INTEGER PRIMARY KEY AUTOINCREMENT,
            NAME TEXT NOT NULL,
            DESCRIPTION TEXT NOT NULL);";

            using var cmdcreate = new SqliteCommand(CreatTable, con);
            cmdcreate .ExecuteNonQuery();


            string insertquery = @"INSERT INTO SERVICE
            (NAME,DESCRIPTION)
            VALUES(@NAME,@DESCRIPTION)";


            using var cmd = new SqliteCommand(insertquery, con);
          
            cmd.Parameters.AddWithValue("@Name", md.Name);
            cmd.Parameters.AddWithValue("@DESCRIPTION", md.Description);



            int rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }
        public async static Task<bool> update(ServiceModel md)
        {



            using var con = DBHelper.GetSqliteConnection();
            await con.OpenAsync();


            string update = @" Update  SERVICE
          set Name=@Name,
            DESCRIPTION=@DESCRIPTION
             where ID=@ID;
             
        ;";






            using var cmd = new SqliteCommand(update, con);
           
            cmd.Parameters.AddWithValue("@Name", md.Name);
            cmd.Parameters.AddWithValue("@DESCRIPTION", md.Description);
            cmd.Parameters.AddWithValue("@ID", md.ID);



            int rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async static Task<bool> delete(int id)
        {



            using var con = DBHelper.GetSqliteConnection();
            await con.OpenAsync();


            string delte = @" DELETE FROM SERVICE 
                WHERE ID =@ID";


            using var cmd = new SqliteCommand(delte, con);
           

            cmd.Parameters.AddWithValue("@ID", id);



            int rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }
        public async static Task<List<ServiceModel>> Get()
        {


            using var con = DBHelper.GetSqliteConnection();
            await con.OpenAsync();
            var ser = new List<ServiceModel>();

            string select = @" slect ID,NAME ,DESCRIPTION FROM SERVICE";
            using var cmd = new SqliteCommand(select, con);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                ser.Add(new ServiceModel
                {
                    ID = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = reader.GetString(2)
                });






            }

            return ser;
        }

    }
}

