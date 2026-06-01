using Prishusoft_Api.Entity;
using System.Data;
using System.Data.SqlClient;

namespace Prishusoft_Api.Dal
{
    public class Dal_Default
    {
        private string _connectionstring;
        public Dal_Default(IConfiguration configuration)
        {
            _connectionstring = configuration.GetConnectionString("DefaultConnection");
        }
        public DataTable LoginCheck(En_Login objen)
        {
            SqlConnection con = new SqlConnection(_connectionstring);
            SqlDataAdapter da = new SqlDataAdapter("login_check", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@Username",objen.Username);
            da.SelectCommand.Parameters.AddWithValue("@Password",objen.Password);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public DataSet GetAll()
        {
            SqlConnection con = new SqlConnection(_connectionstring);
            SqlDataAdapter da = new SqlDataAdapter("employee_getall", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet list = new DataSet();
            da.Fill(list, "employeegetall");
            return list;
        }
        public En_Default GetById(int Id)
        {
            SqlConnection con = new SqlConnection(_connectionstring);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("employee_getbyid", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("Id", Id);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    En_Default b = new En_Default();
                    b.Id = Convert.ToInt32(dr["Id"]);
                    b.Firstname = dr["Firstname"].ToString();
                    b.Lastname = dr["Lastname"].ToString();
                    b.EmailAddress = dr["EmailAddress"].ToString();
                    b.Phonenumber = dr["Phonenumber"].ToString();
                    b.DesignationIdRef = Convert.ToInt32(dr["DesignationIdRef"]);
                    b.GradeIdref = Convert.ToInt32(dr["GradeIdref"]);

                    if (dr["DocumentId"] != DBNull.Value)
                    {
                        b.Document = new En_EmployeeDocument();
                        b.Document.DocumentId = Convert.ToInt32(dr["DocumentId"]);
                        b.Document.EmployeeId = Convert.ToInt32(dr["Id"]);
                        b.Document.DocumentName = dr["DocumentName"].ToString();
                        b.Document.FileName = dr["FileName"].ToString();
                        b.Document.FilePath = dr["FilePath"].ToString();
                        b.Document.FileType = dr["FileType"].ToString();
                        b.Document.FileSize = dr["FileSize"] != DBNull.Value ? Convert.ToInt64(dr["FileSize"]) : null;
                    }
                    return b;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                con.Close();
            }
        }


        public DataSet Loaddropdown(int val, int parentid)
        {
            SqlConnection con = new SqlConnection(_connectionstring);

            SqlCommand cmd = new SqlCommand("get_loaddropdown", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@val", val);
            cmd.Parameters.AddWithValue("@parentid", parentid);


            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet list = new DataSet();
            da.Fill(list, "dropdowngetall");
            return list;
        }

        public int InsertUpdate(En_Default objen)
        {
            int i = 0;

            SqlConnection con = new SqlConnection(_connectionstring);

            SqlTransaction transaction = null;

            try
            {
                con.Open();

                transaction = con.BeginTransaction();

                string filepath = "";

                if (objen.File != null)
                {
                    string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads");

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string filename = Guid.NewGuid().ToString() + "_" + objen.File.FileName;

                    string fullpath = Path.Combine(folderPath, filename);

                    using (var stream = new FileStream(fullpath, FileMode.Create))
                    {
                        objen.File.CopyTo(stream);
                    }

                    filepath = "/Uploads/" + filename;
                }


                SqlCommand cmd = new SqlCommand("employee_insertupdate", con);

                cmd.Transaction = transaction;

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", objen.Id);

                cmd.Parameters.AddWithValue("@Firstname", objen.Firstname);

                cmd.Parameters.AddWithValue("@Lastname", (object?)objen.Lastname ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@EmailAddress", objen.EmailAddress);

                cmd.Parameters.AddWithValue("@Phonenumber", (object?)objen.Phonenumber ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@DesignationIdRef", objen.DesignationIdRef);

                cmd.Parameters.AddWithValue("@GradeIdref", objen.GradeIdref);

                int EmployeeId = Convert.ToInt32(cmd.ExecuteScalar());

                // =========================
                // Document Save
                // =========================

                if (objen.File != null)
                {
                    SqlCommand doccmd = new SqlCommand("employee_document_insert", con);

                    doccmd.Transaction = transaction;

                    doccmd.CommandType = CommandType.StoredProcedure;

                    doccmd.Parameters.AddWithValue("@EmployeeId",EmployeeId);

                    doccmd.Parameters.AddWithValue("@DocumentName",objen.File.FileName);

                    doccmd.Parameters.AddWithValue("@FileName",objen.File.FileName);

                    doccmd.Parameters.AddWithValue("@FilePath",filepath);

                    doccmd.Parameters.AddWithValue("@FileType",objen.File.ContentType);

                    doccmd.Parameters.AddWithValue("@FileSize",objen.File.Length);

                    doccmd.ExecuteNonQuery();
                }

                transaction.Commit();

                i = 1;
            }
            catch
            {
                transaction?.Rollback();

                i = 0;
            }
            finally
            {
                con.Close();
            }

            return i;
        }

        //public int InsertUpdate(En_Default objen)
        //{
        //    Int32 i = 0;
        //    SqlConnection con = new SqlConnection(_connectionstring);
        //    try
        //    {
        //        con.Open();
        //        SqlCommand cmd = new SqlCommand("employee_insertupdate", con);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@ID", objen.Id);
        //        cmd.Parameters.AddWithValue("@Firstname", objen.Firstname);
        //        cmd.Parameters.AddWithValue("@Lastname", objen.Lastname);
        //        cmd.Parameters.AddWithValue("@EmailAddress", objen.EmailAddress);
        //        cmd.Parameters.AddWithValue("@Phonenumber", objen.Phonenumber);
        //        cmd.Parameters.AddWithValue("@DesignationIdRef", objen.DesignationIdRef);
        //        cmd.Parameters.AddWithValue("@GradeIdref", objen.GradeIdref);

        //        int EmployeeId = Convert.ToInt32(cmd.ExecuteScalar());

        //        if (objen.Document != null)
        //        {
        //            SqlCommand doccmd =
        //                new SqlCommand("employee_document_insert", con);

        //            doccmd.CommandType = CommandType.StoredProcedure;

        //            doccmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);

        //            doccmd.Parameters.AddWithValue("@DocumentName",
        //                (object?)obj.Document.DocumentName ?? DBNull.Value);

        //            doccmd.Parameters.AddWithValue("@FileName",
        //                (object?)obj.Document.FileName ?? DBNull.Value);

        //            doccmd.Parameters.AddWithValue("@FilePath",
        //                (object?)obj.Document.FilePath ?? DBNull.Value);

        //            doccmd.Parameters.AddWithValue("@FileType",
        //                (object?)obj.Document.FileType ?? DBNull.Value);

        //            doccmd.Parameters.AddWithValue("@FileSize",
        //                (object?)obj.Document.FileSize ?? DBNull.Value);

        //            doccmd.ExecuteNonQuery();
        //        }

        //        cmd.ExecuteNonQuery();
        //        i = 1;
        //    }
        //    catch (Exception ex)
        //    {
        //        i = 0;
        //    }
        //    finally
        //    {
        //        con.Close();
        //    }
        //    return i;
        //}

        public int Delete(int Id)
        {
            Int32 i = 0;
            SqlConnection con = new SqlConnection(_connectionstring);
            try
            {
                con.Open();

                string filepath = "";

                SqlCommand getcmd = new SqlCommand("SELECT TOP 1 FilePath FROM EmployeeDocuments WHERE EmployeeId=@Id",con);

                getcmd.Parameters.AddWithValue("@Id", Id);

                object result = getcmd.ExecuteScalar();

                if (result != null)
                {
                    filepath = result.ToString();
                }
                
                if (!string.IsNullOrEmpty(filepath))
                {
                    string fullpath =Path.Combine(Directory.GetCurrentDirectory(),"wwwroot",filepath.TrimStart('/').Replace("/", "\\"));
                    if (File.Exists(fullpath))
                    {
                        File.Delete(fullpath);
                    }
                }

                SqlCommand cmd = new SqlCommand("employee_delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.ExecuteNonQuery();
                i = 1;
            }
            catch (Exception ex)
            {
                return -1;
            }
            finally
            {
                con.Close();
            }
            return i;
        }
    }
}
