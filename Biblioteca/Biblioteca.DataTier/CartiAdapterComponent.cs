using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Biblioteca.DataSet;

namespace Biblioteca.DataTier
{
	public partial class CartiAdapterComponent : Component
	{
		private readonly SqlConnection _connection;
		private readonly SqlDataAdapter _adapter;
		public CartiAdapterComponent()
		{
			InitializeComponent();
			var cs = ConfigurationManager.ConnectionStrings["BibliotecaDb"].ConnectionString;
			_connection = new SqlConnection(cs);
			_adapter = new SqlDataAdapter("SELECT CarteId, Titlu, AnPublicare, Descriere, EdituraId FROM Carti", _connection);
			var builder = new SqlCommandBuilder(_adapter);
			builder.ConflictOption = ConflictOption.OverwriteChanges;
			_adapter.UpdateCommand = builder.GetUpdateCommand();
			_adapter.InsertCommand = new SqlCommand(@"INSERT INTO Carti (Titlu, AnPublicare, Descriere, EdituraId) VALUES (@Titlu, @AnPublicare, @Descriere, @EdituraId); SET @CarteId = CAST(SCOPE_IDENTITY() AS int); ", _connection);
			_adapter.InsertCommand.Parameters.Add("@Titlu", SqlDbType.NVarChar, 200, "Titlu");
			_adapter.InsertCommand.Parameters.Add("@AnPublicare", SqlDbType.Int, 0, "AnPublicare");
			var pDesc = _adapter.InsertCommand.Parameters.Add("@Descriere", SqlDbType.NVarChar, -1, "Descriere");
			pDesc.IsNullable = true;
			_adapter.InsertCommand.Parameters.Add("@EdituraId", SqlDbType.Int, 0, "EdituraId");
			var pId = _adapter.InsertCommand.Parameters.Add("@CarteId", SqlDbType.Int, 0, "CarteId");
			pId.Direction = ParameterDirection.Output;
			_adapter.InsertCommand.UpdatedRowSource = UpdateRowSource.OutputParameters;
			_adapter.DeleteCommand = new SqlCommand("DELETE FROM Carti WHERE CarteId = @CarteId", _connection);
			var pDel = _adapter.DeleteCommand.Parameters.Add("@CarteId", SqlDbType.Int, 0, "CarteId");
			pDel.SourceVersion = DataRowVersion.Original;
		}
		public void Fill(BibliotecaDataSet ds) => _adapter.Fill(ds.Carti);
		public int Update(BibliotecaDataSet ds) => _adapter.Update(ds.Carti);
		public int DeleteById(int carteId)
		{
			using (var cmd = new SqlCommand("DELETE FROM Carti WHERE CarteId = @id", _connection))
			{
				if (_connection.State != ConnectionState.Open)
					_connection.Open();
				cmd.Parameters.Add("@id", SqlDbType.Int).Value = carteId;
				return cmd.ExecuteNonQuery();
			}
		}
	}
}
