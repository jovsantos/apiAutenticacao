using apiAutenticacao.Models.DTO;

namespace apiAutenticacao.Models.Response
{
    public class ResponseLogin : ResponseDTO
    {
        public ResponseLogin()
        {

        }

        public string Token { get; set; }


    }
}
