namespace Client.Util
{
    public class UrlFactory
    {
        string _baseEndPoint;
        string _actionMethod;
        Dictionary<string, object> _parameters;

        public UrlFactory Init(string BaseEndPoint, string ActionMethod)
        {
            this._baseEndPoint = BaseEndPoint;
            this._actionMethod = ActionMethod;
            this._parameters = new Dictionary<string, object>();

            return this;
        }

        public UrlFactory AddParam(string ParamName, object ParamValue)
        {
            this._parameters.Add(ParamName, ParamValue);

            return this;
        }

        public string Create()
        {
            var url = $"{this._baseEndPoint}/{this._actionMethod}";
            if (this._parameters.Count == 0)
                return url;

            var queryParams = "";
            foreach (var param in this._parameters)
            {
                queryParams += $"&{param.Key}={Uri.EscapeDataString(param.Value?.ToString() ?? "")}";
            }

            queryParams = queryParams.Trim('&');
            url = $"{url}?{queryParams}";

            return url;
        }
    }
}
