<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FrmOrganigramaArbol.aspx.cs" Inherits="WebApplicationOrganigrama.Organigrama.FrmOrganigramaArbol" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Organigrama de Puestos</title>
    <script src="https://cdn.balkan.app/orgchart.js"></script>
    <style>
        html, body {
            margin: 0;
            padding: 0;
            width: 100%;
            height: 100%;
            overflow: hidden;
            font-family: Helvetica;
        }

        #tree {
            width: 100%;
            height: 100%;
        }
    </style>
</head>
<body>
    <center>
        <h1 style="font-family: 'Gill Sans', 'Gill Sans MT', Calibri, 'Trebuchet MS', sans-serif">Organigrama de Jerarquía Unidad - Desarollo de Sistemas</h1>
    </center>
    <form id="form1" runat="server">
        <div id="tree"></div>
        <script>
            let chart = new OrgChart(document.getElementById("tree"), {
                template: "ula",
                mouseScrool: OrgChart.none,
                nodeBinding: {
                    field_0: "Employee Name",
                    field_1: "Title",
                    img_0: "Photo"
                },
                editForm: {
                    photoBinding: 'Photo'
                },
                nodeMenu: {
                    details: { text: "Details" },
                    //edit: { text: "Edit" },
                    //add: { text: "Add" },
                    //    remove: { text: "Remove" }
                }
            });

            chart.on('init', function (sender) {
                // sender.editUI.show(1);
            });

            chart.load(<%= empleadosJson %>);
        </script>
    </form>
</body>
</html>
