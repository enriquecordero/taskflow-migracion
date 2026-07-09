<%-- ============================================================
     PANTALLA LEGACY (segunda pantalla del inventario)
     Lista de proyectos (Repeater) + alta rápida en la misma página.
     Úsala para practicar el patrón ya fijado con Tareas.
     ============================================================ --%>
<%@ Page Language="C#" AutoEventWireup="true"
         CodeBehind="Proyectos.aspx.cs" Inherits="TaskFlow.Legacy.Proyectos"
         MasterPageFile="~/Site.Master" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h1>Proyectos</h1>

    <asp:Label ID="lblError" runat="server" CssClass="error" ForeColor="Red" />

    <div class="alta">
        <asp:TextBox ID="txtNombre" runat="server" placeholder="Nombre del proyecto" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombre"
             ErrorMessage="El nombre es obligatorio." Display="Dynamic" ForeColor="Red" />
        <asp:Button ID="btnCrear" runat="server" Text="Crear" OnClick="btnCrear_Click" />
    </div>

    <%-- 🅰️ VA A ANGULAR: el Repeater se vuelve @for sobre una signal<Project[]> --%>
    <asp:Repeater ID="rptProyectos" runat="server">
        <HeaderTemplate><ul class="lista"></HeaderTemplate>
        <ItemTemplate>
            <li>
                <strong><%# Eval("Name") %></strong>
                <span class="tareas"><%# Eval("TaskCount") %> tareas</span>
            </li>
        </ItemTemplate>
        <FooterTemplate></ul></FooterTemplate>
    </asp:Repeater>

</asp:Content>
