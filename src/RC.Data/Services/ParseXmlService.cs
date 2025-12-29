using RC.Data.DTOs;
using RC.Data.DTOs.Parsed;
using RC.Data.DTOs.Raw;
using Serilog;
using System.Xml.Linq;

namespace RC.Data.Services
{
    public class ParseXmlService
    {
        public ParseXmlService()
        {
            
        }

        /// <summary>Obtiene el XMl de la base de datos y lo transforma en objeto</summary>
        public InfoParseDTO Parse(string xml)
        {
            XDocument doc = null;
            var infoParseDTO = new InfoParseDTO();

            // valido que el xml este correcto y lo transformo a xml
            try
            {
                doc = XDocument.Parse(xml);
            }
            catch (Exception ex)
            {
                // registro el error pero no detengo el proceso
                Log.Error(ex, "XML no valido " +  xml);
                return infoParseDTO;

            }

            // obtengo el elemento info
            var info = doc.Element("Info");

            // valido que exista
            if (info == null) {
                return infoParseDTO;
            }
                
            // superficie
            var superficieElement = info.Element("Superficie");
            if (superficieElement == null)
                return infoParseDTO;

            infoParseDTO.Superficie = double.Parse(superficieElement.Value.Replace(',', '.'),
                                          System.Globalization.CultureInfo.InvariantCulture);

            // poblacion
            var poblacionElement = info.Element("Poblacion");
            if (poblacionElement == null)
                return infoParseDTO;

            infoParseDTO.Poblacion = double.Parse(poblacionElement.Value.Replace(',', '.'),
                                          System.Globalization.CultureInfo.InvariantCulture);

            // densidad
            var densidadAttribute = poblacionElement.Attribute("Densidad");
            if (densidadAttribute == null)
                return infoParseDTO;

            infoParseDTO.Densidad = double.Parse(densidadAttribute.Value.Replace(',', '.'),
                                          System.Globalization.CultureInfo.InvariantCulture);

            return infoParseDTO;
        }

        
        /// <summary>obtiene un objeto InfoParseDTO y lo transforma en XML</summary>
        public string ToXml(InfoParseDTO dto)
        {
            var doc = new XDocument(
                new XElement("Info",
                    new XElement("Superficie", dto.Superficie.ToString(System.Globalization.CultureInfo.InvariantCulture)),
                    new XElement("Poblacion",
                        new XAttribute("Densidad", dto.Densidad.ToString(System.Globalization.CultureInfo.InvariantCulture)),
                        dto.Poblacion.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    )
                )
            );

            return doc.ToString();
        }


        /// <summary>Obtiene ComunaDTO y lo transforma a ComunaInfoDTO parseando el xml desde la base de datos</summary>
        public ComunaInfoDTO GetParsedXmlFromComuna(ComunaDTO comuna)
        {
            var xmlParsed = Parse(comuna.InformacionAdicional);

            return new ComunaInfoDTO
            {
                idComuna = comuna.idComuna,
                idRegion = comuna.idRegion,
                Comuna = comuna.Comuna,
                Superficie = xmlParsed.Superficie,
                Poblacion = xmlParsed.Poblacion,
                Densidad = xmlParsed.Densidad
            };
        }
    }
}
