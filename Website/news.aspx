<%@ Page Title="" Language="C#" MasterPageFile="~/PageMaster.Master" AutoEventWireup="true" CodeBehind="news.aspx.cs" Inherits="Website.news" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Header Start -->
    <div class="container-fluid bg-breadcrumb" style="background-image: url('images/1.gif');" runat="server" id="sectblog">
        <div class="container text-center py-5" style="max-width: 900px;">
            <h4 class="text-white display-4 mb-4 wow fadeInDown" data-wow-delay="0.1s" runat="server" id="nouvel">News & Activities</h4>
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
                <h4 class="text-primary" style="color: #50B280 !important;">The News</h4>
                <h1 class="display-8 mb-4">Discover What REFEADES Does</h1>
                <div class="container-sm d-flex mb-4" style="max-width: 100%;">
                    <div class="flex-fill p-1" style="background-color: black;"></div>

                    <div class="flex-fill p-1" style="background-color: black;"></div>

                    <div class="flex-fill p-1" style="background-color: wheat;"></div>
                </div>
            </div>
            <div class="row g-4 justify-content-center">
                <div class="input-group">

                    <asp:DropDownList ID="drpd_categ" class="form-control" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drpd_categ_SelectedIndexChanged" Style="margin-left: 10px;">
                        <asp:ListItem>Display by categories</asp:ListItem>
                        <asp:ListItem>By years</asp:ListItem>
                        <asp:ListItem>By months</asp:ListItem>
                    </asp:DropDownList>
                    <input type="text" class="form-control p-3" runat="server" id="txt_srch" placeholder="Search here" style="margin-left: 10px;">
                    <button class="btn btn-primary px-4" runat="server" id="btnsearch" onserverclick="btn_srch_Click"><i class="bi bi-search"></i></button>


                </div>



                <asp:ListView ID="listblog" runat="server" DataKeyNames="id"
                    GroupPlaceholderID="groupPlaceHolder1"
                    ItemPlaceholderID="itemPlaceHolder1" OnPagePropertiesChanging="OnPagePropertiesChanging"
                    OnItemCommand="listv_ItemCommand">

                    <EmptyDataTemplate>
                        <h2 class="mb-4 text-center text-danger">Aucune activité effectuée</h2>
                    </EmptyDataTemplate>

                    <ItemTemplate>
                        <div class="col-lg-4 col-md-6">

                            <div class="blog-card-v2">

                                <div class="blog-img-v2">

                                    <img src='<%# string.Concat("../files/blog/",Eval("photo")) %>' alt="blog">

                                    <div class="overlay-v2"></div>

                                    <div class="meta-v2">
                                        <span><i class="fa fa-calendar"></i><%# Eval("DatePub", "{0:dd MMM yyyy}") %></span>
                                        <span><i class="fa fa-eye"></i><%# Eval("NombreVues") %></span>
                                    </div>

                                    <asp:LinkButton runat="server"
                                        CommandName="view"
                                        CommandArgument='<%# Eval("name") %>'
                                        CssClass="title-v2">
                    <%# Eval("titre") %>
                                    </asp:LinkButton>

                                </div>

                                <div class="blog-body-v2">

                                    <p class="author-v2">
                                        Par <b><%# Eval("presentateur") %></b>
                                    </p>

                                    <p class="desc-v2">
                                        <%# Eval("description") %>
                                    </p>

                                    <asp:LinkButton runat="server"
                                        CommandName="view"
                                        CommandArgument='<%# Eval("name") %>'
                                        CssClass="btn-read-v2">
                    Lire l’article →
                                    </asp:LinkButton>

                                </div>

                            </div>

                        </div>
                    </ItemTemplate>
                    <LayoutTemplate>
                        <asp:PlaceHolder runat="server" ID="groupPlaceHolder1"></asp:PlaceHolder>
                        <asp:DataPager ID="DataPager1" runat="server" PagedControlID="listblog" PageSize="50">
                            <Fields>
                                <asp:NextPreviousPagerField ButtonType="Link" ShowFirstPageButton="false" ShowPreviousPageButton="true" ShowNextPageButton="false" />
                                <asp:NumericPagerField ButtonType="Link" />
                                <asp:NextPreviousPagerField ButtonType="Link" ShowNextPageButton="true" ShowLastPageButton="false" ShowPreviousPageButton="false" />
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

    <!-- Projet End -->
    <style>
        /* Force les images du blog à avoir la même hauteur et largeur */
        .blog-img-fixed img {
            width: 100%;
            height: 250px; /* hauteur fixe pour toutes les images */
            object-fit: cover; /* recadre l'image sans la déformer */
            border-radius: 0.25rem 0.25rem 0 0; /* coins arrondis seulement en haut */
        }
    </style>
    <style>
        .blog-item {
            transition: all 0.3s ease;
            background-color: #fff;
        }

            .blog-item:hover {
                transform: translateY(-6px);
                box-shadow: 0 10px 25px rgba(80,178,128,0.25);
            }

        .blog-img {
            height: 250px;
            overflow: hidden;
            position: relative;
        }

        .blog-photo {
            height: 100%;
            width: 100%;
            object-fit: cover; /* ✅ rend toutes les images de même taille */
            transition: transform 0.4s ease;
        }

        .blog-item:hover .blog-photo {
            transform: scale(1.05);
        }

        .blog-category {
            background-color: #50B280;
            font-size: 0.85rem;
            font-weight: 600;
        }

        .blog-content {
            border-top: 3px solid #50B280;
        }

        .img-fixed {
            width: 100%;
            height: 220px;
            object-fit: cover;
            border-top-left-radius: 8px;
            border-top-right-radius: 8px;
        }

        .titre-fixe {
            height: 50px; /* même hauteur pour tous */
            overflow: hidden; /* cache le surplus */
            display: -webkit-box;
            -webkit-line-clamp: 2; /* max 2 lignes */
            -webkit-box-orient: vertical;
        }
        /* IMAGE MEME TAILLE */
        .img-blog {
            height: 220px;
            object-fit: cover;
        }

        /* TITRE MEME HAUTEUR */
        .titre-blog {
            height: 50px;
            overflow: hidden;
            display: -webkit-box;
            -webkit-line-clamp: 2;
            -webkit-box-orient: vertical;
        }

        /* DESCRIPTION MEME HAUTEUR */
        .desc-blog {
            height: 60px;
            overflow: hidden;
        }

        /* CARTE UNIFORME */
        .blog-item {
            height: 100%;
        }
        /* CARD */
        .blog-card {
            border-radius: 12px;
            overflow: hidden;
            background: #fff;
            box-shadow: 0 5px 20px rgba(0,0,0,0.08);
            transition: 0.3s;
        }

            .blog-card:hover {
                transform: translateY(-8px);
            }

        /* IMAGE */
        .blog-image {
            position: relative;
            height: 220px;
            overflow: hidden;
        }

            .blog-image img {
                width: 100%;
                height: 100%;
                object-fit: cover;
            }

        /* OVERLAY */
        .overlay {
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background: linear-gradient(to top, rgba(0,0,0,0.7), transparent);
        }

        /* BADGE */
        .blog-badge {
            position: absolute;
            top: 10px;
            left: 10px;
            display: flex;
            gap: 10px;
        }

            .blog-badge span {
                background: rgba(0,0,0,0.6);
                color: #fff;
                padding: 5px 10px;
                border-radius: 20px;
                font-size: 12px;
            }

        /* TITRE SUR IMAGE */
        .blog-title {
            position: absolute;
            bottom: 10px;
            left: 15px;
            right: 15px;
            color: #fff;
            font-size: 18px;
            font-weight: bold;
            text-decoration: none;
            display: -webkit-box;
            -webkit-line-clamp: 2;
            -webkit-box-orient: vertical;
            overflow: hidden;
        }

        /* BODY */
        .blog-body {
            padding: 20px;
        }

        /* AUTHOR */
        .author {
            font-size: 13px;
            color: #777;
        }

        /* DESCRIPTION */
        .desc {
            height: 60px;
            overflow: hidden;
            font-size: 14px;
        }

        /* BUTTON */
        .read-more {
            display: inline-block;
            margin-top: 10px;
            color: #008374;
            font-weight: bold;
            text-decoration: none;
        }

            .read-more:hover {
                text-decoration: underline;
            }
        /* HERO SECTION */
        .hero-section {
            position: relative;
            background-size: cover;
            background-position: center;
            background-attachment: fixed; /* PARALLAX */
            padding: 120px 0;
            min-height: 500px;
        }

            /* OVERLAY DEGRADE */
            .hero-section::before {
                content: "";
                position: absolute;
                inset: 0;
                background: linear-gradient(to right, rgba(0,0,0,0.8), rgba(0,0,0,0.4));
                z-index: 1;
            }

        /* CONTENU AU-DESSUS */
        .hero-content {
            position: relative;
            z-index: 2;
        }

        /* STAT BOX */
        .stat-box {
            background: rgba(255,255,255,0.1);
            padding: 20px;
            text-align: center;
            border-radius: 10px;
            backdrop-filter: blur(5px);
            color: #fff;
            transition: 0.3s;
        }

            .stat-box:hover {
                background: rgba(255,255,255,0.2);
            }

            .stat-box h2 {
                font-size: 28px;
                font-weight: bold;
            }

        /* BOUTONS */
        .btn-primary {
            background-color: #008374;
            border: none;
        }

            .btn-primary:hover {
                background-color: #006d63;
            }

        .btn-outline-light:hover {
            background-color: white;
            color: black;
        }
        /* CARD */
        .blog-card-v2 {
            background: #fff;
            border-radius: 15px;
            overflow: hidden;
            box-shadow: 0 8px 25px rgba(0,0,0,0.08);
            transition: 0.4s;
        }

            .blog-card-v2:hover {
                transform: translateY(-10px);
                box-shadow: 0 15px 35px rgba(0,0,0,0.15);
            }

        /* IMAGE */
        .blog-img-v2 {
            position: relative;
            height: 230px;
            overflow: hidden;
        }

            .blog-img-v2 img {
                width: 100%;
                height: 100%;
                object-fit: cover;
                transition: 0.5s;
            }

        .blog-card-v2:hover img {
            transform: scale(1.1);
        }

        /* OVERLAY */
        .overlay-v2 {
            position: absolute;
            inset: 0;
            background: linear-gradient(to top, rgba(0,0,0,0.75), rgba(0,0,0,0.1));
        }

        /* META */
        .meta-v2 {
            position: absolute;
            top: 12px;
            left: 12px;
            display: flex;
            gap: 10px;
        }

            .meta-v2 span {
                background: rgba(0,0,0,0.6);
                color: #fff;
                font-size: 12px;
                padding: 5px 10px;
                border-radius: 20px;
            }

        /* TITRE SUR IMAGE */
        .title-v2 {
            position: absolute;
            bottom: 15px;
            left: 15px;
            right: 15px;
            color: #fff;
            font-size: 18px;
            font-weight: bold;
            text-decoration: none;
            display: -webkit-box;
            -webkit-line-clamp: 2;
            -webkit-box-orient: vertical;
            overflow: hidden;
        }

        /* BODY */
        .blog-body-v2 {
            padding: 18px;
        }

        /* AUTHOR */
        .author-v2 {
            font-size: 13px;
            color: #777;
            margin-bottom: 8px;
        }

        /* DESCRIPTION */
        .desc-v2 {
            font-size: 14px;
            color: #444;
            height: 55px;
            overflow: hidden;
        }

        /* BUTTON */
        .btn-read-v2 {
            display: inline-block;
            margin-top: 10px;
            color: #008374;
            font-weight: bold;
            text-decoration: none;
            transition: 0.3s;
        }

            .btn-read-v2:hover {
                color: #005f55;
                transform: translateX(5px);
            }
    </style>

</asp:Content>
