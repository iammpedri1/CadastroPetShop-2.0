using MySql.Data.MySqlClient;
namespace CadastroPetShop
{
    public static class Conexao
    {
        // Ajuste para a sua máquina se o MySQL local usar outros dados.
        public const string StringConexao = "Server=localhost;Database=petshop_tecnico;Uid=root;Pwd=;";
    }

    public static class Autenticacao
    {
        public static bool Validar(string usuario, string senha)
        {
            using (var conexao = new MySqlConnection(Conexao.StringConexao))
            {
                conexao.Open();

                using (var cmd = new MySqlCommand("SELECT senha_hash FROM usuarios WHERE usuario = @usuario LIMIT 1", conexao))
                {
                    cmd.Parameters.Add("@usuario", MySqlDbType.VarChar).Value = usuario;
                    var resultado = cmd.ExecuteScalar();
                    var senhaHash = Convert.ToString(resultado)?.Trim();

                    if (string.IsNullOrWhiteSpace(senhaHash))
                    {
                        return false;
                    }

                    try
                    {
                        return BCrypt.Net.BCrypt.Verify(senha, senhaHash);
                    }
                    catch (Exception)
                    {
                        // Hash salvo em formato inválido não é uma senha válida.
                        return false;
                    }
                }
            }
        }

        public static string GerarHashSenha(string senha)
        {
            return BCrypt.Net.BCrypt.HashPassword(senha);
        }
    }
}