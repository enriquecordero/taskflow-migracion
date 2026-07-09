<%-- ============================================================
     PANTALLA LEGACY (formulario — punto de partida del workshop)
     Alta y edición de una tarea. Misma página sirve para "nueva"
     (sin id) y "editar" (?id=N). Validación con validators de servidor.
     ============================================================ --%>
<%@ Page Language="C#" AutoEventWireup="true"
         CodeBehind="Editar.aspx.cs" Inherits="TaskFlow.Legacy.Editar"
         MasterPageFile="~/Site.Master" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h1><asp:Literal ID="litTitulo" runat="server" Text="Nueva tarea" /></h1>

    <asp:Label ID="lblError" runat="server" CssClass="error" ForeColor="Red" />

    <div class="campo">
        <label>Título</label>
        <asp:TextBox ID="txtTitulo" runat="server" MaxLength="120" />
        <%-- 🅰️➕⚙️ VA A ANGULAR *y* AL BACKEND: Validators.required + ValidationProblem (doble capa) --%>
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitulo"
             ErrorMessage="El título es obligatorio." Display="Dynamic" ForeColor="Red" />
    </div>

    <div class="campo">
        <label>Descripción</label>
        <asp:TextBox ID="txtDescripcion" runat="server" TextMode="MultiLine" Rows="3" />
    </div>

    <div class="campo">
        <label>Prioridad</label>
        <asp:DropDownList ID="ddlPrioridad" runat="server">
            <asp:ListItem Value="Low">Baja</asp:ListItem>
            <asp:ListItem Value="Medium" Selected="True">Media</asp:ListItem>
            <asp:ListItem Value="High">Alta</asp:ListItem>
        </asp:DropDownList>
    </div>

    <div class="campo">
        <label>Vence</label>
        <asp:TextBox ID="txtVence" runat="server" TextMode="Date" />
    </div>

    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
    <a href="Tareas.aspx">Cancelar</a>

</asp:Content>
