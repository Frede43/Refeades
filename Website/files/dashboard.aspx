<%@ Page Title="Tableau de Bord" Language="C#" MasterPageFile="~/files/OfficeMaster.Master" AutoEventWireup="true" CodeBehind="dashboard.aspx.cs" Inherits="Website.files.dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

		<div class="xs-pd-20-10 pd-ltr-20">
		
			<div class="row clearfix progress-box">
				
				
				<div class="col-lg-3 col-md-6 col-sm-12 mb-30">
					<div class="card-box pd-30 height-100-p">
						<div class="progress-box text-center">
							<h1 class="text-blue padding-top-10 h1" runat="server" id="txtblog">Nouvelle(s)/News</h1>
							<h5 class="text-blue padding-top-10 h5">Nouvelle(s)/Actualités</h5>
							
						</div>
					</div>
				</div>
				
				
				<div class="col-lg-3 col-md-6 col-sm-12 mb-30">
					<div class="card-box pd-30 height-100-p">
						<div class="progress-box text-center">
						<h1 class="text-blue padding-top-10 h1" runat="server" id="txtpartenaire">Partenaire(s)</h1>
							<h5 class="text-blue padding-top-10 h5">Partenaire(s)</h5>
							
						</div>
					</div>
				</div>
				<div class="col-lg-3 col-md-6 col-sm-12 mb-30">
					<div class="card-box pd-30 height-100-p">
						<div class="progress-box text-center">
							<h1 class="text-blue padding-top-10 h1" runat="server" id="txtmessage">Message(s) du site</h1>
							<h5 class="text-blue padding-top-10 h5">Message(s) du site</h5>
							
						</div>
					</div>
				</div>

			</div>
            	<div class="page-header">
			<div class="row">
				 <div class="container">
      
        <div class="row block-9 justify-content-center mb-5">
          <div class="col-md-12 mb-md-5">
          	<h2 class="text-center">Liste des Messages de Personnes qui vous contactent</h2>
                <asp:Label ID="nbr" runat="server" Text="" Font-Bold="true"></asp:Label>Messages(s)
              
               <input type="text" class="form-control" runat="server" id="txt_srch" placeholder="votre mot clé de recherche">
                    <span class="input-group-btn">
                      <button class="btn btn-info btn-fix" type="button" runat="server" id="btnsearch" onserverclick="btn_srch_Click">Recherche</button>
                    </span>

                  <div  class="table-responsive">
                          <asp:GridView ID="gdv" runat="server" DataKeyNames="message_site_id" class="table table-striped"
             ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" EmptyDataText="Aucune Donnée Trouvée pour votre Rercherche" FooterStyle-Font-Bold="true"
             EditRowStyle-Font-Bold="true" EmptyDataRowStyle-Font-Names="century" EmptyDataRowStyle-Font-Size="X-Large" EmptyDataRowStyle-HorizontalAlign="Center"
              GridLines="None" AllowPaging="True" cellspacing="0" width="100%" PageSize="100" OnRowCommand="gdv_RowCommand"
            > 
                <AlternatingRowStyle BackColor="#DCDCDC" />
      
                <Columns>
                     <asp:TemplateField HeaderText="Expéditeur">
                        <ItemTemplate>
                            <asp:Label ID="lb_ndm" runat="server" Text='<%# Eval("name_exp") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tél">
                        <ItemTemplate>
                            <asp:Label ID="lb_nm" runat="server" Text='<%# Eval("tel_exp") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                     
                    <asp:TemplateField HeaderText="E-mail">
                        <ItemTemplate>
                            <asp:Label ID="lb_nmcds" runat="server" Text='<%# Eval("mail_exp") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Corps du Message">
                        <ItemTemplate>
                            <asp:Label ID="lb_nmst" runat="server" Text='<%# Eval("message") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
					    <asp:TemplateField HeaderText="Date d'Envoie">
                        <ItemTemplate>
                            <asp:Label ID="lb_nmdst" runat="server" Text='<%# Eval("dateenvoie_msg") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                     <asp:TemplateField HeaderText="Action" FooterText="Action">
                        <ItemTemplate>
                         
                            <asp:Button ID="btn_del" class="btn btn-danger btn-fix" runat="server" CommandArgument='<%# Eval("message_site_id") %>' Text="Delete" CommandName="delete" OnClientClick=" return confirm('Voulez-Vous vraiment supprimer??')"  />
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                </Columns>

<EditRowStyle Font-Bold="True"></EditRowStyle>

<EmptyDataRowStyle HorizontalAlign="Center" Font-Names="century" Font-Size="X-Large"></EmptyDataRowStyle>
               
            </asp:GridView>
          </div>
             <div class="col-md-4 mb-md-5">
                 
                 </div>
        </div>
      </div>
			</div>
			</div>
		</div>
            </div>

</asp:Content>
