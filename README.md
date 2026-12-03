<details open>
  <summary><b>Estructura Inicial del Proyecto</b></summary>
 
 # Sistema Escolar de Santo Tomas

## Compilar el backend

Con el SDK de .NET 10 instalado, abre una terminal en la carpeta que contiene
`CentroSantoTomas.slnx` y ejecuta:

```bash
dotnet build CentroSantoTomas.slnx
```

Este comando compila los cuatro proyectos de la solución: Application, Domain,
Infrastructure y WebApi.

## Ejecutar la API

Desde la carpeta que contiene `CentroSantoTomas.slnx`, ejecuta:

```bash
dotnet run --project CentroSantoTomas.WebApi
```

Mantén la terminal abierta. Copia la dirección que aparece junto a
`Now listening on`, pégala en el navegador y añade `/weatherforecast` al final.

La respuesta esperada es una lista de cinco pronósticos de ejemplo en formato JSON.

Para detener la API, presiona `Ctrl + C` en la terminal.

## Estructura del proyecto

En la carpeta principal se encuentra `CentroSantoTomas.slnx`, la solución
que agrupa los cuatro proyectos del backend.

| Carpeta                           | Responsabilidad prevista                    |
| ----------------------------------| ------------------------------------------- |
| `CentroSantoTomas.Domain`         | Definir las entidades y reglas del colegio. |
| `CentroSantoTomas.Application`    | Coordinar tareas del sistema, como consultar el estado de cuenta de un alumno. |
| `CentroSantoTomas.Infrastructure` | Implementar el acceso a la base de datos. |
| `CentroSantoTomas.WebApi`         | Recibir solicitudes HTTP y devolver respuestas al cliente. |

## Sistema de carpetas 

```text
CentroSantoTomas/
├── CentroSantoTomas.Application/
│   └── Dtos.cs
│   └── Interfaces.cs
│       └── Repositories.cs
│       └── Services.cs
│   └── Services.cs
├── CentroSantoTomas.Domain/
│   └── Entities.cs
├── CentroSantoTomas.Infrastructure/
│   └── Data.cs
│   └── Repositories.cs
├── CentroSantoTomas.WebApi/
│   └── Program.cs
└── README.md
```

## Dependencias entre proyectos

Cada flecha apunta al proyecto del que depende el proyecto de origen. 

```drawio
<mxfile>
  <diagram id="iWXLuvAJhDmjlgs5GZ1b" name="Page-1">
    <mxGraphModel dx="979" dy="709" grid="1" gridSize="10" guides="1" tooltips="0" connect="1" arrows="1" fold="1" page="1" pageScale="1" pageWidth="850" pageHeight="1100" math="0" shadow="0">
      <root>
        <mxCell id="0" />
        <mxCell id="1" parent="0" />
        <UserObject label="" mermaidData="{&#xa;  &quot;data&quot;: &quot;flowchart LR\r\n    WebApi --&gt;|depende de| Application\r\n    WebApi --&gt;|depende de| Infrastructure\r\n    Infrastructure --&gt;|depende de| Application\r\n    Application --&gt;|depende de| Domain&quot;,&#xa;  &quot;config&quot;: null&#xa;}" id="10">
          <mxCell connectable="0" parent="1" style="group;transparentBounds=1;editIcon=1;lockedGroup=0;groupPadding=10;" vertex="1">
            <mxGeometry as="geometry" />
          </mxCell>
        </UserObject>
        <UserObject label="WebApi" mermaidId="n:WebApi" mermaidBaseStyle="html=1;whiteSpace=wrap;strokeWidth=1;fillColor=light-dark(#ECECFF,#1f2020);strokeColor=light-dark(#9370DB,#cccccc);fontColor=light-dark(#333333,#cccccc);fontFamily=Trebuchet MS,Verdana,Arial,sans-serif;fontSize=16;" mermaidBaseValue="WebApi" id="2">
          <mxCell parent="10" style="html=1;whiteSpace=wrap;strokeWidth=1;fillColor=light-dark(#ECECFF,#1f2020);strokeColor=light-dark(#9370DB,#cccccc);fontColor=light-dark(#333333,#cccccc);fontFamily=Trebuchet MS,Verdana,Arial,sans-serif;fontSize=16;" vertex="1">
            <mxGeometry height="54" width="113" x="10" y="18" as="geometry" />
          </mxCell>
        </UserObject>
        <UserObject label="Application" mermaidId="n:Application" mermaidBaseStyle="html=1;whiteSpace=wrap;strokeWidth=1;fillColor=light-dark(#ECECFF,#1f2020);strokeColor=light-dark(#9370DB,#cccccc);fontColor=light-dark(#333333,#cccccc);fontFamily=Trebuchet MS,Verdana,Arial,sans-serif;fontSize=16;" mermaidBaseValue="Application" id="3">
          <mxCell parent="10" style="html=1;whiteSpace=wrap;strokeWidth=1;fillColor=light-dark(#ECECFF,#1f2020);strokeColor=light-dark(#9370DB,#cccccc);fontColor=light-dark(#333333,#cccccc);fontFamily=Trebuchet MS,Verdana,Arial,sans-serif;fontSize=16;" vertex="1">
            <mxGeometry height="54" width="141" x="550" y="18" as="geometry" />
          </mxCell>
        </UserObject>
        <UserObject label="Infrastructure" mermaidId="n:Infrastructure" mermaidBaseStyle="html=1;whiteSpace=wrap;strokeWidth=1;fillColor=light-dark(#ECECFF,#1f2020);strokeColor=light-dark(#9370DB,#cccccc);fontColor=light-dark(#333333,#cccccc);fontFamily=Trebuchet MS,Verdana,Arial,sans-serif;fontSize=16;" mermaidBaseValue="Infrastructure" id="4">
          <mxCell parent="10" style="html=1;whiteSpace=wrap;strokeWidth=1;fillColor=light-dark(#ECECFF,#1f2020);strokeColor=light-dark(#9370DB,#cccccc);fontColor=light-dark(#333333,#cccccc);fontFamily=Trebuchet MS,Verdana,Arial,sans-serif;fontSize=16;" vertex="1">
            <mxGeometry height="54" width="159" x="257" y="54" as="geometry" />
          </mxCell>
        </UserObject>
        <UserObject label="Domain" mermaidId="n:Domain" mermaidBaseStyle="html=1;whiteSpace=wrap;strokeWidth=1;fillColor=light-dark(#ECECFF,#1f2020);strokeColor=light-dark(#9370DB,#cccccc);fontColor=light-dark(#333333,#cccccc);fontFamily=Trebuchet MS,Verdana,Arial,sans-serif;fontSize=16;" mermaidBaseValue="Domain" id="5">
          <mxCell parent="10" style="html=1;whiteSpace=wrap;strokeWidth=1;fillColor=light-dark(#ECECFF,#1f2020);strokeColor=light-dark(#9370DB,#cccccc);fontColor=light-dark(#333333,#cccccc);fontFamily=Trebuchet MS,Verdana,Arial,sans-serif;fontSize=16;" vertex="1">
            <mxGeometry height="54" width="113" x="825" y="18" as="geometry" />
          </mxCell>
        </UserObject>
        <UserObject label="depende de" mermaidId="e:WebApi-&gt;Application#0" mermaidBaseStyle="curved=1;startArrow=none;endArrow=block;endSize=7;strokeColor=light-dark(#333333,#cccccc);html=1;fontSize=16;labelBackgroundColor=light-dark(#E8E8E88D,#2a2a2a8D);fontFamily=Trebuchet MS,Verdana,Arial,sans-serif;fontColor=light-dark(#333333,#cccccc);exitX=1;exitY=0.2;entryX=0;entryY=0.17;" mermaidBaseValue="depende de" id="6">
          <mxCell edge="1" parent="10" source="2" style="curved=1;startArrow=none;endArrow=block;endSize=7;strokeColor=light-dark(#333333,#cccccc);html=1;fontSize=16;labelBackgroundColor=light-dark(#E8E8E88D,#2a2a2a8D);fontFamily=Trebuchet MS,Verdana,Arial,sans-serif;fontColor=light-dark(#333333,#cccccc);exitX=1;exitY=0.2;entryX=0;entryY=0.17;" target="3">
            <mxGeometry relative="1" as="geometry">
              <Array as="points">
                <mxPoint x="190" y="10" />
                <mxPoint x="337" y="10" />
                <mxPoint x="483" y="10" />
              </Array>
            </mxGeometry>
          </mxCell>
        </UserObject>
        <UserObject label="depende de" mermaidId="e:WebApi-&gt;Infrastructure#0" mermaidBaseStyle="curved=1;startArrow=none;endArrow=block;endSize=7;strokeColor=light-dark(#333333,#cccccc);html=1;fontSize=16;labelBackgroundColor=light-dark(#E8E8E88D,#2a2a2a8D);fontFamily=Trebuchet MS,Verdana,Arial,sans-serif;fontColor=light-dark(#333333,#cccccc);exitX=1;exitY=0.81;entryX=0;entryY=0.5;" mermaidBaseValue="depende de" id="7">
          <mxCell edge="1" parent="10" source="2" style="curved=1;startArrow=none;endArrow=block;endSize=7;strokeColor=light-dark(#333333,#cccccc);html=1;fontSize=16;labelBackgroundColor=light-dark(#E8E8E88D,#2a2a2a8D);fontFamily=Trebuchet MS,Verdana,Arial,sans-serif;fontColor=light-dark(#333333,#cccccc);exitX=1;exitY=0.81;entryX=0;entryY=0.5;" target="4">
            <mxGeometry relative="1" as="geometry">
              <Array as="points">
                <mxPoint x="190" y="81" />
              </Array>
            </mxGeometry>
          </mxCell>
        </UserObject>
        <UserObject label="depende de" mermaidId="e:Infrastructure-&gt;Application#0" mermaidBaseStyle="curved=1;startArrow=none;endArrow=block;endSize=7;strokeColor=light-dark(#333333,#cccccc);html=1;fontSize=16;labelBackgroundColor=light-dark(#E8E8E88D,#2a2a2a8D);fontFamily=Trebuchet MS,Verdana,Arial,sans-serif;fontColor=light-dark(#333333,#cccccc);exitX=1;exitY=0.5;entryX=0;entryY=0.85;" mermaidBaseValue="depende de" id="8">
          <mxCell edge="1" parent="10" source="4" style="curved=1;startArrow=none;endArrow=block;endSize=7;strokeColor=light-dark(#333333,#cccccc);html=1;fontSize=16;labelBackgroundColor=light-dark(#E8E8E88D,#2a2a2a8D);fontFamily=Trebuchet MS,Verdana,Arial,sans-serif;fontColor=light-dark(#333333,#cccccc);exitX=1;exitY=0.5;entryX=0;entryY=0.85;" target="3">
            <mxGeometry relative="1" as="geometry">
              <Array as="points">
                <mxPoint x="483" y="81" />
              </Array>
            </mxGeometry>
          </mxCell>
        </UserObject>
        <UserObject label="depende de" mermaidId="e:Application-&gt;Domain#0" mermaidBaseStyle="curved=1;startArrow=none;endArrow=block;endSize=7;strokeColor=light-dark(#333333,#cccccc);html=1;fontSize=16;labelBackgroundColor=light-dark(#E8E8E88D,#2a2a2a8D);fontFamily=Trebuchet MS,Verdana,Arial,sans-serif;fontColor=light-dark(#333333,#cccccc);exitX=1;exitY=0.5;entryX=0;entryY=0.5;" mermaidBaseValue="depende de" id="9">
          <mxCell edge="1" parent="10" source="3" style="curved=1;startArrow=none;endArrow=block;endSize=7;strokeColor=light-dark(#333333,#cccccc);html=1;fontSize=16;labelBackgroundColor=light-dark(#E8E8E88D,#2a2a2a8D);fontFamily=Trebuchet MS,Verdana,Arial,sans-serif;fontColor=light-dark(#333333,#cccccc);exitX=1;exitY=0.5;entryX=0;entryY=0.5;" target="5">
            <mxGeometry relative="1" as="geometry">
              <Array as="points" />
            </mxGeometry>
          </mxCell>
        </UserObject>
      </root>
    </mxGraphModel>
  </diagram>
</mxfile>

```


</details>



