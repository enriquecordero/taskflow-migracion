<%-- ============================================================
     PANTALLA LEGACY (punto de partida del workshop)
     Lista de tareas con filtro por estado y borrado.
     Todo mezclado: HTML + eventos de servidor + ViewState.
     ============================================================ --%>
<%@ Page Language="C#" AutoEventWireup="true"
         CodeBehind="Tareas.aspx.cs" Inherits="TaskFlow.Legacy.Tareas"
         MasterPageFile="~/Site.Master" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h1>Tareas</h1>
    <a href="Editar.aspx">+ Nueva tarea</a>

    <%-- ❌ MUERE: mensaje de error vía servidor. En Angular es un signal `error` + bloque @if. --%>
    <asp:Label ID="lblError" runat="server" CssClass="error" ForeColor="Red" />

    <div class="filtro">
        Estado:
        <asp:DropDownList ID="ddlEstado" runat="server" AutoPostBack="true"
                          OnSelectedIndexChanged="ddlEstado_Changed">
            <asp:ListItem Value="">Todos</asp:ListItem>
            <asp:ListItem Value="Todo">Pendiente</asp:ListItem>
            <asp:ListItem Value="InProgress">En progreso</asp:ListItem>
            <asp:ListItem Value="Done">Completada</asp:ListItem>
        </asp:DropDownList>
    </div>

    <asp:GridView ID="gvTareas" runat="server" AutoGenerateColumns="false"
                  DataKeyNames="Id" OnRowCommand="gvTareas_RowCommand"
                  CssClass="grid" EmptyDataText="No hay tareas.">
        <Columns>
            <asp:HyperLinkField DataTextField="Title" HeaderText="Título"
                                DataNavigateUrlFields="Id"
                                DataNavigateUrlFormatString="Editar.aspx?id={0}" />
            <asp:BoundField DataField="Priority" HeaderText="Prioridad" />
            <asp:BoundField DataField="Status"   HeaderText="Estado" />
            <asp:BoundField DataField="DueDate"  HeaderText="Vence"
                            DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="false" />
            <asp:ButtonField CommandName="Borrar" Text="Eliminar" ButtonType="Button" />
        </Columns>
    </asp:GridView>

</asp:Content>
