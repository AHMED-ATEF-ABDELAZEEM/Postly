namespace Postly.Application.Common.Result
{
    public class Error
    {
        private readonly string _code;
        private readonly string _description;

        public Error(string code, string description)
        {
            _code = code;
            _description = description;
        }

        public static Error None = new Error(string.Empty, string.Empty);
    }
}