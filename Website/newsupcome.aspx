<%@ Page Title="" Language="C#" MasterPageFile="~/PageMaster.Master" AutoEventWireup="true" CodeBehind="newsupcome.aspx.cs" Inherits="Website.newsupcome" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <!-- Header Start -->
        <div class="container-fluid bg-breadcrumb" style="background-image: url('images/1.gif');" runat="server" id="sectblog">
            <div class="container text-center py-5" style="max-width: 900px;" >
                <h4 class="text-white display-4 mb-4 wow fadeInDown" data-wow-delay="0.1s"  runat="server" id="nouvel">News & Activities</h4>
                <ol class="breadcrumb d-flex justify-content-center mb-0 wow fadeInDown" data-wow-delay="0.3s">
                    <li class="breadcrumb-item"><a href="home.aspx">Home</a></li>
                    <li class="breadcrumb-item"><a href="#">News</a></li>
                </ol>    
            </div>
        </div>
        <!-- Header End -->
       <!-- Blog Start -->
    <div class="container-fluid blog py-5">
        <div class="container py-5">
            <div class="text-center mx-auto pb-5 wow fadeInUp" data-wow-delay="0.2s" style="max-width: 800px;">
                <h4 class="display-6 mb-3" style="color:  #50B280;">Upcoming Announcements/Events</h4>
                <h1 class="display-8 mb-4">Discover What APM Will Do</h1>
                <div class="container-sm d-flex mb-4" style="max-width: 300px;">
            <div class="flex-fill p-1" style="background-color:#634E39;"></div>

            <div class="flex-fill p-1" style="background-color:#F26B5F;"></div>

            <div class="flex-fill p-1" style="background-color:#50B280;"></div>
        </div>
            </div>
            <div class="row g-4 justify-content-center">
                 <div class="input-group">
                             
                            <input type="text" class="form-control p-3" runat="server" id="txt_srch" placeholder="Search here" style="margin-left:10px;">
                            <button class="btn btn-primary px-4" runat="server" id="btnsearch" onserverclick="btn_srch_Click"><i class="bi bi-search"></i></button>
                    
                   
                     </div>
              
                 <asp:ListView ID="listblog" runat="server" DataKeyNames="id" 
                             GroupPlaceholderID="groupPlaceHolder1"
     ItemPlaceholderID="itemPlaceHolder1" OnPagePropertiesChanging="OnPagePropertiesChanging"
                             OnItemCommand="listv_ItemCommand">
				<EmptyDataTemplate>
   <h2 class="mb-4" style="color:red; text-align:center;">No upcoming activities</h2>
</EmptyDataTemplate>
					<ItemTemplate>
                 
                <div class="col-lg-6 col-xl-4 wow fadeInUp" data-wow-delay="0.2s">
                    <div class="blog-item">
                        <div class="blog-img">
                            <img src='<%# string.Concat("../files/blog/",Eval("photo") ) %>' class="img-fluid rounded-top w-100" alt="">
                            <div class="blog-categiry py-2 px-4">
                                <span><%# Eval("Tag") %></span>
                            </div>
                        </div>
                        <div class="blog-content p-4">
                            <div class="blog-comment d-flex justify-content-between mb-3">
                                <div class="small"><span class="fa fa-user text-primary"></span><%# Eval("presentateur") %></div>
                                <div class="small"><span class="fa fa-calendar text-primary"></span><%# Eval("DatePub") %></div>
                                <div class="small"><span class="fa fa-eye text-primary"></span><%# Eval("NombreVues") %> vus</div>
                            </div>
                              <asp:LinkButton class="h4 d-inline-block mb-3" runat="server" CommandName="view" CommandArgument='<%# Eval("name") %>'><%# Eval("titre") %></asp:LinkButton>
                          <%--    <p class="mb-3"><%# Eval("description") %></p>--%>
                          <asp:LinkButton class="btn p-0" runat="server" CommandName="view" CommandArgument='<%# Eval("name") %>'>Lire plus<i class="fa fa-arrow-right"></i></asp:LinkButton>

                        </div>
                    </div>
                </div>
             
                        </ItemTemplate>
					
                              <LayoutTemplate>
                           <asp:PlaceHolder runat="server" ID="groupPlaceHolder1"></asp:PlaceHolder>
                         <asp:DataPager ID="DataPager1" runat="server" PagedControlID="listblog" PageSize="50">
                        
                             <Fields>
                            <asp:NextPreviousPagerField ButtonType="Link"  ShowFirstPageButton="false" ShowPreviousPageButton="true"
                                 ShowNextPageButton="false" />
                            <asp:NumericPagerField ButtonType="Link"  />
                            <asp:NextPreviousPagerField ButtonType="Link" ShowNextPageButton="true" ShowLastPageButton="false"
                                 ShowPreviousPageButton="false"  />
                        </Fields>
                                 
                    </asp:DataPager>
                    </LayoutTemplate>
                   <GroupTemplate>
                        <asp:PlaceHolder runat="server" ID="itemPlaceHolder1"></asp:PlaceHolder>
                   </GroupTemplate>
                          
				</asp:ListView>
                       
                        
             
            </div>
        </div>
    </div>
    <!-- Blog End -->

 
</asp:Content>
