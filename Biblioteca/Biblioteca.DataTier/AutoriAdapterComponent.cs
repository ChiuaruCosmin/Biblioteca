using System.ComponentModel;
using System.Configuration;
using System.Data.SqlClient;
using Biblioteca.DataSet;

namespace Biblioteca.DataTier
{
	public partial class AutoriAdapterComponent : Component
	{
		private readonly SqlConnection _connection;
		private readonly SqlDataAdapter _adapter;
		public AutoriAdapterComponent()
		{
			InitializeComponent();
			var cs = ConfigurationManager.ConnectionStrings["BibliotecaDB"].ConnectionString;
			_connection = new SqlConnection(cs);
			_adapter = new SqlDataAdapter("SELECT AutorId, NumeComplet FROM Autori ORDER BY NumeComplet", _connection);
			var builder = new SqlCommandBuilder(_adapter);
		}
		public void Fill(BibliotecaDataSet ds) => _adapter.Fill(ds.Autori);
		public int Update(BibliotecaDataSet ds) => _adapter.Update(ds.Autori);
	}
}
