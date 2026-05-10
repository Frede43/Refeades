<%@ Page Language="C#" AutoEventWireup="true"  MasterPageFile="~/PageMaster.Master" CodeBehind="503.aspx.cs" Inherits="Website._503" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="error-page d-flex align-items-center flex-wrap justify-content-center pd-20">
		<div class="pd-10">
			<div class="error-page-wrap text-center">
				<h1>503</h1>
				<h3>Ce site sera opérationnel dans quelques minutes.</h3>
				<p>Veuillez essayer après un certain temps</p>
				<div class="pt-20 mx-auto max-width-200">
					<a href="files/dashboard.aspx" class="btn btn-primary btn-block btn-lg">Retour</a>
				</div>
			</div>
		</div>
	</div>
	</asp:Content>