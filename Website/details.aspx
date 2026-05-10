<%@ Page Title="" Language="C#" MasterPageFile="~/PageMaster.Master" AutoEventWireup="true" CodeBehind="details.aspx.cs" Inherits="Website.details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Header Start -->
    <div class="container-fluid bg-breadcrumb" runat="server" id="sectblogdetail" style="background-image: url('images/1.gif');">
        <div class="container text-center py-5" style="max-width: 900px;">
            <h4 class="text-white display-4 mb-4 wow fadeInDown" data-wow-delay="0.1s" runat="server" id="txttitle">News & Activities</h4>
            <ol class="breadcrumb d-flex justify-content-center mb-0 wow fadeInDown" data-wow-delay="0.3s">
                <li class="breadcrumb-item"><a href="home.aspx">Home</a></li>
                <li class="breadcrumb-item"><a href="#">News</a></li>
            </ol>
        </div>
    </div>
    <!-- Header End -->
    <!-- Blog Start -->
    <div class="container-fluid py-5 wow fadeInUp" data-wow-delay="0.1s">
        <div class="container py-5">
            <div class="row g-5">
                <div class="col-lg-8">
                    <div class="row" runat="server" visible="true" id="princip">
                        <!-- Blog Detail Start -->
                        <!-- Blog Detail Start -->
                        <div class="blog-detail mb-5">

                            <!-- Image principale -->
                            <div class="blog-detail-img mb-4">
                                <img class="img-fluid w-100 rounded" src="images/10.jpeg" alt="Blog Image" runat="server" id="img">
                            </div>

                            <!-- Métadonnées -->
                            <div class="blog-meta mb-3" style="color: #008374;">
                                Published on 
        <span runat="server" class="fa fa-calendar" id="txtdate">Date</span>, 
        by <span runat="server" class="fa fa-user" id="txtauteur">Author</span>, 
        <span runat="server" class="fa fa-eye" id="txtvue">Views</span>,  
        <span runat="server" class="fa fa-comment" id="txtcomment">Comments</span>
                            </div>

                            <!-- Titre -->
                            <h1 class="blog-title mb-4" runat="server" id="txttitle2" style="color: #50B280;">
                            </h1>

                            <!-- Résumé / Contenu -->
                            <div class="blog-content" runat="server" id="txtresume" style="color: #333;">
                                <p>
                                </p>
                            </div>

                        </div>
                        <!-- Blog Detail End -->

                      
   <!-- Social Share Start -->
<div class="container my-4">
    <div class="d-flex flex-wrap justify-content-center align-items-center gap-2">
        <span class="me-2">Partager ce projet :</span>

        <!-- Facebook -->
        <a runat="server" ID="shareFacebook" target="_blank" CssClass="btn btn-primary btn-sm">
            <i class="fab fa-facebook-f"></i> Facebook
        </a>

        <!-- Twitter -->
        <a runat="server" ID="shareTwitter" target="_blank" CssClass="btn btn-info btn-sm">
            <i class="fab fa-twitter"></i> Twitter
        </a>

        <!-- LinkedIn -->
        <a runat="server" ID="shareLinkedIn" target="_blank" CssClass="btn btn-sm" style="background-color:#0077b5; color:white;">
            <i class="fab fa-linkedin-in"></i> LinkedIn
        </a>

        <!-- WhatsApp -->
        <a runat="server" ID="shareWhatsApp" target="_blank" CssClass="btn btn-success btn-sm">
            <i class="fab fa-whatsapp"></i> WhatsApp
        </a>

        <!-- Email -->
        <a runat="server" ID="shareEmail" CssClass="btn btn-secondary btn-sm">
            <i class="fa fa-envelope"></i> Email
        </a>
    </div>
</div>
<!-- Social Share End -->


                        <!-- Comment List Start -->
                        <div class="mb-5">
                            <div class="section-title section-title-sm position-relative pb-3 mb-4">
                                <h3 class="mb-0" runat="server" id="nbrecomment">0 Comments</h3>
                            </div>
                            <asp:ListView ID="listcomment" runat="server">
                                <EmptyItemTemplate>Aucun Commentaire</EmptyItemTemplate>
                                <ItemTemplate>
                                    <div class="d-flex mb-4">
                                        <img src="../images/emptyuser.png" class="img-fluid rounded" style="width: 45px; height: 45px;">
                                        <div class="ps-3">
                                            <h6><a href=""><%# Eval("name") %></a> <small><i>,Publié le <%# Eval("DatePub") %></i></small></h6>
                                            <p><%# Eval("comment") %></p>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:ListView>

                        </div>
                        <!-- Comment List End -->

                        <!-- Comment Form Start -->
                        <div class="bg-light rounded p-5">

                            <div class="row g-3">

                                <div class="col-12">
                                    <input type="text" class="form-control bg-white border-0" runat="server" placeholder="Renseigner votre nom" id="txt_nm" style="height: 55px;">
                                </div>
                                <div class="col-12">
                                    <textarea class="form-control bg-white border-0" rows="5" id="txt_comment" runat="server" placeholder="votre commentaire au post"></textarea>
                                </div>
                                <div class="col-12">
                                    <asp:Button ID="bntcomment" class="btn btn-primary w-100 py-3" runat="server" Text="Poster votre commentaire" OnClick="bntcomment_Click" />

                                </div>
                            </div>

                        </div>
                        <!-- Comment Form End -->
                    </div>
                    <div class="row" runat="server" visible="false" id="second">
                        <div class="container-fluid blog py-5">
                            <div class="container py-5">
                                <div class="text-center mx-auto pb-5 wow fadeInUp" data-wow-delay="0.2s" style="max-width: 800px;">
                                    <h1 class="display-6 mb-3" style="color: #50B280;">Les Nouvelles</h1>
                                    <div class="container-sm d-flex mb-4" style="max-width: 300px;">
                                        <div class="flex-fill p-1" style="background-color: #634E39;"></div>

                                        <div class="flex-fill p-1" style="background-color: #F26B5F;"></div>

                                        <div class="flex-fill p-1" style="background-color: #50B280;"></div>
                                    </div>
                                </div>
                                <div class="row g-4 justify-content-center">

                                    <asp:ListView ID="listblog" runat="server" DataKeyNames="id"
                                        GroupPlaceholderID="groupPlaceHolder1"
                                        ItemPlaceholderID="itemPlaceHolder1" OnPagePropertiesChanging="OnPagePropertiesChanging"
                                        OnItemCommand="listv_ItemCommand">
                                        <EmptyDataTemplate>
                                            <h2 class="mb-4" style="color: red; text-align: center;">Aucune activité effectuée</h2>
                                        </EmptyDataTemplate>
                                        <ItemTemplate>
                                            <div class="col-lg-6 col-xl-4 wow fadeInUp" data-wow-delay="0.3s">
                                                <div class="blog-item shadow-sm rounded-3 overflow-hidden">
                                                    <div class="blog-img position-relative">
                                                        <!-- Image uniforme -->
                                                        <img src='<%# string.Concat("../files/blog/",Eval("photo") ) %>'
                                                            alt="Image de l'article"
                                                            class="img-fluid w-100 blog-photo" />


                                                    </div>

                                                    <!-- Contenu de l'article -->
                                                    <div class="blog-content p-4 bg-white">
                                                        <div class="blog-meta d-flex justify-content-between mb-3 small text-muted">
                                                            <span><i class="fa fa-user text-success me-1"></i><%# Eval("presentateur") %></span>
                                                            <span><i class="fa fa-calendar text-success me-1"></i><%# Eval("DatePub") %></span>
                                                            <span><i class="fa fa-eye text-success me-1"></i><%# Eval("NombreVues") %> vus</span>
                                                        </div>

                                                        <asp:LinkButton CssClass="h5 d-inline-block mb-3 text-dark text-decoration-none fw-bold"
                                                            runat="server" CommandName="viewprojeacti" CommandArgument='<%# Eval("name") %>'>
  <%# Eval("titre") %>
                                                        </asp:LinkButton>

                                                        <asp:LinkButton CssClass="btn btn-link text-success p-0"
                                                            runat="server" CommandName="viewprojeacti" CommandArgument='<%# Eval("name") %>'>
  Lire plus <i class="fa fa-arrow-right ms-1"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                            </div>
                                        </ItemTemplate>
                                        <LayoutTemplate>
                                            <asp:PlaceHolder runat="server" ID="groupPlaceHolder1"></asp:PlaceHolder>
                                            <asp:DataPager ID="DataPager1" runat="server" PagedControlID="listblog" PageSize="50">

                                                <Fields>
                                                    <asp:NextPreviousPagerField ButtonType="Link" ShowFirstPageButton="false" ShowPreviousPageButton="true"
                                                        ShowNextPageButton="false" />
                                                    <asp:NumericPagerField ButtonType="Link" />
                                                    <asp:NextPreviousPagerField ButtonType="Link" ShowNextPageButton="true" ShowLastPageButton="false"
                                                        ShowPreviousPageButton="false" />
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

                    </div>

                </div>

                <!-- Sidebar Start -->
                <div class="col-lg-4">
                    <!-- Search Form Start -->
                    <div class="mb-5 wow slideInUp" data-wow-delay="0.1s">
                        <div class="input-group">
                            <input type="text" class="form-control p-3" runat="server" id="txt_srch" placeholder="Faites votre recherche ici">
                            <button class="btn btn-primary px-4" runat="server" id="btnsearch" onserverclick="btn_srch_Click"><i class="bi bi-search"></i></button>
                        </div>
                    </div>
                    <!-- Search Form End -->

                    <!-- Category Start -->
                    <div class="mb-5 wow slideInUp" data-wow-delay="0.1s">
                        <div class="section-title section-title-sm position-relative pb-3 mb-4">
                            <h3 class="mb-0">

                                <a class="btn btn-primary" runat="server" id="voirtouract" onserverclick="voirtouract_ServerClick">Voir toutes les activités</a>

                            </h3>
                        </div>
                        <div class="section-title section-title-sm position-relative pb-3 mb-4">
                            <h4 class="mb-0">
                                <a class="btn btn-danger" runat="server" id="voirtouractblog" onserverclick="voirtouractblog_ServerClick">Voir toutes les activités à venir</a>
                                <br />
                                <br />
                                <span runat="server" id="cato">Afficher les actualités par Categories : </span>
                            </h4>
                        </div>
                        <div class="link-animated d-flex flex-column justify-content-start">
                            <asp:ListView ID="listcategorie" runat="server" DataKeyNames="id" OnItemCommand="listcategorie_ItemCommand">
                                <EmptyDataTemplate>
                                    <h2 class="mb-4" style="color: red; text-align: center;">Aucune categorie</h2>
                                </EmptyDataTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton class="h5 fw-semi-bold bg-light rounded py-2 px-3 mb-2" runat="server" CommandName="viewcat" CommandArgument='<%# Eval("id") %>'><span><i class="bi bi-arrow-right me-2"></i><%# Eval("NMCAT") %></span></asp:LinkButton>

                                </ItemTemplate>

                            </asp:ListView>
                        </div>
                    </div>
                    <!-- Category End -->

                    <!-- Recent Post Start -->
                    <div class="mb-5 wow slideInUp" data-wow-delay="0.1s">
                        <div class="section-title section-title-sm position-relative pb-3 mb-4">
                            <h3 class="mb-0" runat="server" id="activte1">Posts similaires</h3>
                        </div>
                        <asp:ListView ID="listv" runat="server" DataKeyNames="id" OnItemCommand="listv_ItemCommand">
                            <EmptyDataTemplate>
                                <h2 class="mb-4" style="color: red; text-align: center;">Aucune activité n'est programmée</h2>
                            </EmptyDataTemplate>
                            <ItemTemplate>
                                <div class="d-flex rounded overflow-hidden mb-3">
                                    <img class="img-fluid" src='<%# string.Concat("../files/blog/",Eval("video")) %>' style="width: 100px; height: 100px; object-fit: cover;" alt="">
                                    <asp:LinkButton class="h5 fw-semi-bold d-flex align-items-center bg-light px-3 mb-0" runat="server" CommandName="viewprojeacti" CommandArgument='<%# Eval("name") %>'><span><%# Eval("titre") %></span></asp:LinkButton>

                                    </a>
                                </div>
                            </ItemTemplate>
                        </asp:ListView>

                    </div>
                    <!-- Recent Post End -->

                    <!-- Image Start -->
                    <div class="mb-5 wow slideInUp" data-wow-delay="0.1s">
                        <img src="images/8.jpeg" runat="server" id="img1" alt="" class="img-fluid rounded">
                        <p runat="server" id="resumepost" style="width: 100%; height: 200px; border: none;"></p>
                    </div>
                    <!-- Image End -->

                    <!-- Tags Start -->
                    <div class="mb-5 wow slideInUp" data-wow-delay="0.1s">

                        <div class="section-title section-title-sm position-relative pb-3 mb-4">
                            <h3 class="mb-0">Tag Cloud</h3>
                        </div>
                        <div class="d-flex flex-wrap m-n1">
                            <asp:ListView ID="gdvtag" runat="server">
                                <EmptyDataTemplate>
                                    <h2 class="mb-4" style="color: red; text-align: center;">Aucun tag</h2>
                                </EmptyDataTemplate>
                                <ItemTemplate>
                                    <a href="" class="btn btn-light m-1"><%# Eval("NMTAG") %></a>
                                </ItemTemplate>
                            </asp:ListView>

                        </div>
                    </div>
                    <!-- Tags End -->

                    <!-- Sidebar End -->
                </div>
            </div>
        </div>
    </div>
    <!-- Blog End -->

    <style>
        .blog-detail-img img {
            max-height: 450px; /* même hauteur pour toutes les images de détail */
            object-fit: cover;
        }

        .blog-meta span {
            margin-right: 10px;
        }

        .blog-title {
            font-size: 2rem;
            font-weight: 700;
        }

        .blog-content p {
            font-size: 1rem;
            line-height: 1.8;
        }
    </style>

</asp:Content>
