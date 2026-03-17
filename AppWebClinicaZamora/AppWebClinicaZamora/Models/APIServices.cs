namespace AppWebClinicaZamora.Models
{
    public class APIServices //Parece ser como el DbContextDelaClinic
    {
        /// <summary>
        /// Metodo encargado de iniciar la APIClinicaZamora 
        /// </summary>
        /// <returns></returns>
        public HttpClient StartClinicaDocZamora()
        {
            HttpClient client = new HttpClient();

            client.BaseAddress = new Uri("http://www.apizamoraclini25.somee.com/");
            
            return client;
        }
    }//Cierre class
}//Cierre NameSpace
