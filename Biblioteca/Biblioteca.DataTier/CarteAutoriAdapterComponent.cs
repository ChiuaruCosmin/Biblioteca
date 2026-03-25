using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Biblioteca.DataSet;

namespace Biblioteca.DataTier
{
	public partial class CarteAutoriAdapterComponent : Component
	{
		private readonly SqlConnection _connection;
		private readonly SqlDataAdapter _adapter;
		public CarteAutoriAdapterComponent()
		{
			InitializeComponent();
			var cs = ConfigurationManager.ConnectionStrings["BibliotecaDb"].ConnectionString;
			_connection = new SqlConnection(cs);
			_adapter = new SqlDataAdapter("SELECT CarteId, AutorId FROM CarteAutori", _connection);
			var insert = new SqlCommand("INSERT INTO CarteAutori (CarteId, AutorId) VALUES (@CarteId, @AutorId)", _connection);
			insert.Parameters.Add("@CarteId", SqlDbType.Int, 0, "CarteId");
			insert.Parameters.Add("@AutorId", SqlDbType.Int, 0, "AutorId");
			_adapter.InsertCommand = insert;
			var delete = new SqlCommand("DELETE FROM CarteAutori WHERE CarteId=@CarteId AND AutorId=@AutorId", _connection);
			delete.Parameters.Add("@CarteId", SqlDbType.Int, 0, "CarteId");
			delete.Parameters.Add("@AutorId", SqlDbType.Int, 0, "AutorId");
			_adapter.DeleteCommand = delete;
		}
		public int DeleteByCarteId(int carteId)
		{
			using (var cmd = new SqlCommand("DELETE FROM CarteAutori WHERE CarteId = @id", _connection))
			{
				if (_connection.State != ConnectionState.Open)
					_connection.Open();
				cmd.Parameters.Add("@id", SqlDbType.Int).Value = carteId;
				return cmd.ExecuteNonQuery();
			}
		}
		public void Fill(BibliotecaDataSet ds) => _adapter.Fill(ds.CarteAutori);
		public int Update(BibliotecaDataSet ds) => _adapter.Update(ds.CarteAutori);
	}
}
