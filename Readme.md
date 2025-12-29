# App de Regiones y Comunas

Aplicacion de practica desarrollada en `.Net8`, la cual obtiene las Regiones y comunas de chile entre otros datos, a traves de un Store Procedure.

los datos se encuentran guardados en dos tablas relacionadas llamadas `Region` y `Comuna`. En Comuna se guarda un XML con la informacion de la comuna:

* Superficie
* Densidad
* Poblacion

El formato del XML es el siguiente:

```xml
<Info>
	<Superficie>4799.4</Superficie>
	<Poblacion Densidad="51.6">247552</Poblacion>
</Info>
```

Toda esta informacion es mostrada a traves de una Blazor en el cual permite seleccionar la Region, y ver las comunas ya con la informacion separada.

la aplicacion tambien permite editar las comunas, modificando tambien el XML con la informacion obtenida.

# Tecnologias

Las tecnologias aplicadas:

* Net8 en Backend
* Blazor en Frontend
* Sql Server 2019
* EF Core.
* Logs con Serilog v4.3.0



Consultas a Procedimientos almacenados
=> Falta respaldar los SPs de la base de datos
    en que carpeta se dejan estos script?

    validacion SqlException y Exeption que escriben en el log inyectado por dependencias


utilizacion de procedimiento merge

Controller
    creacion y configuracion de middleware para control de errores
        app.UseMiddleware<ExceptionHandleMiddleare>();
        en middleware se le puede configurar el mensaje para desarrollo y para produccion

    controller se conecta directo con la libreria Data
        se valida url que traiga el dato numerico:

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RegionDTO>> GetRegionById(int id)

        [HttpGet("{idRegion:int}/comuna")]
        public async Task<ActionResult> GetComunasByRegion(int idRegion)

        [HttpGet("{idRegion:int}/comuna/{idComuna:int}")]
        public async Task<ActionResult> GetComuna(int idRegion, int idComuna)

        [HttpPost("{idRegion:int}/comuna/")]
        public async Task<ActionResult> UpdateComuna(int idRegion, [FromBody] ComunaInfoDTO comuna)

    los controllers no capturan el error

    => para que sirve el RC.api.http?

Web => Blazor

    Se crea apiservice para hacer las consultas a la api


    Controller llama la aplicacion
        hacer post enviando objeto json:

        var response = await httpClient.PostAsJsonAsync(url, comuna);

** tengo que aprender mas sobre bootstrap y modelado

dropdown:

    @Html.DropDownListFor(
        m => m.idRegion,
        new SelectList(Model.Regiones, "idRegion", "Region", Model.idRegion),
        "-- Seleccione una región --",
        new {   @class = "form-control",
                onchange = "this.form.submit()"
        }
    ) 

    @if (Model.Comunas == null)

    foreach (var c in Model.Comunas)

    <td>@c.idComuna</td>

    @Html.ActionLink("Edit", "Edit", new { idr =c.idRegion, idc=c.idComuna })
    @Html.HiddenFor(m => m.Comuna.idComuna)
    @Html.TextBoxFor(m => m.Comuna.Superficie, new { @class = "form-control", type = "number", step = "0.01" })
    @* *@
    <a href="@Url.Action("Index")" class="btn btn-secondary">Cancelar</a>

var map = new Dictionary<char,int>();


Clean Architecture
