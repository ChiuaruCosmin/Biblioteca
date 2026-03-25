using System.ComponentModel;
using System.Configuration;
using System.Data.SqlClient;
using Biblioteca.DataSet;

namespace Biblioteca.DataTier
{
	public partial class EdituriAdapterComponent : Component
	{
		private readonly SqlConnection _connection;
		private readonly SqlDataAdapter _adapter;
		public EdituriAdapterComponent()
		{
			InitializeComponent();
			var cs = ConfigurationManager.ConnectionStrings["BibliotecaDb"].ConnectionString;
			_connection = new SqlConnection(cs);
			_adapter = new SqlDataAdapter("SELECT EdituraId, Nume FROM Edituri ORDER BY Nume", _connection);
			var builder = new SqlCommandBuilder(_adapter);
		}
		public void Fill(BibliotecaDataSet ds)
		{
			_adapter.Fill(ds.Edituri);
		}
		public int Update(BibliotecaDataSet ds)
		{
			return _adapter.Update(ds.Edituri);
		}
	}
}
