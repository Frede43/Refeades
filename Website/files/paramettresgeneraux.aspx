<%@ Page Title="Parammetres Generaux" validateRequest="false" Language="C#" MasterPageFile="~/files/OfficeMaster.Master" AutoEventWireup="true" CodeBehind="paramettresgeneraux.aspx.cs" Inherits="Website.files.paramettresgeneraux" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="pd-20 card-box mb-30">
        <section class="ftco-section contact-section">
            <div class="container">

                <div class="row block-9 justify-content-center mb-5">
                    <div class="col-md-12 mb-md-5">
                        <h2 class="text-center">Paramètres Généraux</h2>
                        <br />
                        <asp:Label ID="msg_succes" runat="server" Text="Execution Reussie pour cette Opération"></asp:Label>

                        <asp:Label ID="msg_error" runat="server" class="form-control-label" Text="Echec d'Execution pour cette Opération"></asp:Label>

                        <ul class="wizard_steps">
                            <li>
                                <a href="#step-1" runat="server" id="stp1" onserverclick="stp1_ServerClick">

                                    <h3 class="step_descr" style="color: blue;"><span class="step_no">1°. </span><u>Informations sur les images background du site web</u><br />
                                    </h3>
                                </a>
                            </li>
                            <li>
                                <a href="#step-2" runat="server" id="stp2" onserverclick="stp2_ServerClick">

                                    <h3 class="step_descr" style="color: red;"><span class="step_no">2°.</span><u>Informations sur A propos</u><br />
                                    </h3>
                                </a>
                            </li>
                            <li>
                                <a href="#step-3" runat="server" id="stp3" onserverclick="stp3_ServerClick">


                                    <h3 class="step_descr" style="color: black;"><span class="step_no">3°.</span><u>Informations Administratives</u><br />
                                    </h3>

                                </a>
                                  <a href="#step-4" runat="server" id="stp4" onserverclick="stp4_ServerClick" visible="false">


                                    <h3 class="step_descr" style="color: black;"><span class="step_no">4°.</span><u>Hymne National de la République Démocratique du Congo</u><br />
                                    </h3>

                                </a>
                            </li>


                        </ul>
                        <br />
                        <br />
                        <div id="step1" runat="server">
                            <h2 class="StepTitle">Rubrique 1.</h2>
                            <div class="table-responsive">
                                <asp:Table runat="server">

                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <label class="control-label">
                                                Photo/Images 1 de Background Pour la page d'Accueil<span class="required"></span>
                                            </label>
                                            <asp:FileUpload ID="fileimg_home" runat="server" />
                                            <label class="control-label">
                                                Photo/Images 2 de Background Pour la page d'Accueil<span class="required"></span>
                                            </label>
                                            <asp:FileUpload ID="fileimg_home_1" runat="server" />
                                            <div class="form-group">
                                                <label class="control-label">Text d'Affichage 1 </label>

                                                <input id="txt_home" runat="server" type="text" data-parsley-trigger="change" placeholder="Text d'Affichage" autocomplete="off" class="form-control">
                                            </div>
                                            <div class="form-group">
                                                <label class="control-label">Text d'Affichage 2 </label>
                                                <input id="txt_home_1" runat="server" type="text" data-parsley-trigger="change" placeholder="Text d'Affichage" autocomplete="off" class="form-control">
                                            </div>
                                            <div class="form-group">
                                                <label class="control-label">Text d'Affichage 3 </label>
                                                <textarea id="txt_home_2" runat="server" type="text" data-parsley-trigger="change" placeholder="Text d'Affichage" autocomplete="off" class="form-control"></textarea>

                                            </div>
                                            <hr />
                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:Image ID="img_home" runat="server" Style="width: 400px; height: 150px;" />
                                            <br />
                                            <br />
                                            <asp:Image ID="img_home_1" runat="server" Style="width: 400px; height: 150px;" />

                                        </asp:TableCell>

                                    </asp:TableRow>
                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <label class="control-label">
                                                Photo/Images 2 de Background Pour la page d'Accueil<span class="required">*</span>
                                            </label>
                                            <asp:FileUpload ID="fileimg_home1" runat="server" />

                                            <label class="control-label">
                                                Photo/Images 2 de Background Pour la page d'Accueil<span class="required">*</span>
                                            </label>
                                            <asp:FileUpload ID="fileimg_home1_1" runat="server" />

                                            <div class="form-group">
                                                <label class="control-label">Text d'Affichage</label>
                                                <input id="txt_home1" runat="server" type="text" data-parsley-trigger="change" placeholder="Text d'Affichage" autocomplete="off" class="form-control">
                                            </div>

                                            <div class="form-group">
                                                <label class="control-label">Text d'Affichage 2</label>
                                                <input id="txt_home1_1" runat="server" type="text" data-parsley-trigger="change" placeholder="Text d'Affichage" autocomplete="off" class="form-control">
                                            </div>
                                            <div class="form-group">
                                                <label class="control-label">Text d'Affichage 3</label>
                                                <textarea id="txt_home1_2" runat="server" type="text" data-parsley-trigger="change" placeholder="Text d'Affichage" autocomplete="off" class="form-control"></textarea>

                                            </div>
                                            <br />
                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:Image ID="img_home1" runat="server" Style="width: 400px; height: 150px;" />
                                            <br />
                                            <br />
                                            <asp:Image ID="img_home1_1" runat="server" Style="width: 400px; height: 150px;" />
                                        </asp:TableCell>
                                    </asp:TableRow>
                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <label class="control-label">
                                                Photo/Images 3 de Background Pour la page d'Accueil<span class="required">*</span>
                                            </label>
                                            <asp:FileUpload ID="fileimg_home2" runat="server" />

                                            <label class="control-label">
                                                Photo/Images 3 de Background Pour la page d'Accueil<span class="required">*</span>
                                            </label>
                                            <asp:FileUpload ID="fileimg_home2_2" runat="server" />



                                            <div class="form-group">
                                                <label class="control-label">Text d'Affichage</label>
                                                <input id="txt_home2" runat="server" type="text" data-parsley-trigger="change" placeholder="Text d'Affichage" autocomplete="off" class="form-control">
                                            </div>
                                            <div class="form-group">
                                                <label class="control-label">Text d'Affichage</label>
                                                <input id="txt_home2_1" runat="server" type="text" data-parsley-trigger="change" placeholder="Text d'Affichage" autocomplete="off" class="form-control">
                                            </div>
                                            <div class="form-group">
                                                <label class="control-label">Text d'Affichage</label>
                                                <textarea id="txt_home2_2" runat="server" type="text" data-parsley-trigger="change" placeholder="Text d'Affichage" autocomplete="off" class="form-control"></textarea>

                                            </div>
                                            <br />
                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:Image ID="img_home2" runat="server" Style="width: 400px; height: 150px;" />
                                            <br />
                                            <br />
                                            <asp:Image ID="img_home2_1" runat="server" Style="width: 400px; height: 150px;" />


                                        </asp:TableCell>
                                    </asp:TableRow>

                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <label class="control-label">
                                                Photo/Images 4 de Background Pour la page d'Accueil<span class="required">*</span>
                                            </label>
                                            <asp:FileUpload ID="fileimg_home3" runat="server" />

                                            <label class="control-label">
                                                Photo/Images 4 de Background Pour la page d'Accueil<span class="required">*</span>
                                            </label>
                                            <asp:FileUpload ID="fileimg_home3_3" runat="server" />



                                            <div class="form-group">
                                                <label class="control-label">Text d'Affichage</label>
                                                <input id="txt_home3" runat="server" type="text" data-parsley-trigger="change" placeholder="Text d'Affichage" autocomplete="off" class="form-control">
                                            </div>
                                            <div class="form-group">
                                                <label class="control-label">Text d'Affichage</label>
                                                <input id="txt_home3_1" runat="server" type="text" data-parsley-trigger="change" placeholder="Text d'Affichage" autocomplete="off" class="form-control">
                                            </div>
                                            <div class="form-group">
                                                <label class="control-label">Text d'Affichage</label>
                                                <textarea id="txt_home3_2" runat="server" type="text" data-parsley-trigger="change" placeholder="Text d'Affichage" autocomplete="off" class="form-control"></textarea>

                                            </div>
                                            <br />
                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:Image ID="img_home3" runat="server" Style="width: 400px; height: 150px;" />

                                            <br />
                                            <br />
                                            <asp:Image ID="img_home3_1" runat="server" Style="width: 400px; height: 150px;" />


                                        </asp:TableCell>
                                    </asp:TableRow>



                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <label class="control-label">
                                                Photo/Images de Background Pour la page d'A Propos (About) <span class="required">*</span>
                                            </label>
                                            <asp:FileUpload ID="fileimg_about" runat="server" />
                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:Image ID="img_about" runat="server" Style="width: 400px; height: 150px;" />

                                        </asp:TableCell>
                                    </asp:TableRow>

                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <label class="control-label">Photo/Images de Background Pour la page de rapport & Projets </label>
                                            <asp:FileUpload ID="fileimg_rapport" runat="server" />

                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:Image ID="img_rapport" runat="server" Style="width: 400px; height: 150px;" />

                                        </asp:TableCell>
                                    </asp:TableRow>

                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <label class="control-label">Photo/Images de Background Pour la page de Blog </label>
                                            <asp:FileUpload ID="fileimg_blog" runat="server" />

                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:Image ID="img_blog" runat="server" Style="width: 400px; height: 150px;" />

                                        </asp:TableCell>
                                    </asp:TableRow>
                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <label class="control-label">Photo/Images de Background Pour la page de Contact </label>
                                            <asp:FileUpload ID="fileimg_contact" runat="server" />

                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:Image ID="img_contact" runat="server" Style="width: 400px; height: 150px;" />

                                        </asp:TableCell>
                                    </asp:TableRow>
                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <label class="control-label">Photo/Images de Background Pour la page de Equipe </label>
                                            <asp:FileUpload ID="fileimg_equipe" runat="server" />

                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:Image ID="img_equipe" runat="server" Style="width: 400px; height: 150px;" />

                                        </asp:TableCell>
                                    </asp:TableRow>
                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <label class="control-label">Photo/Images de Background Pour le Slogan </label>
                                            <asp:FileUpload ID="fileimg_publicite" runat="server" />
                                            <div class="form-group">
                                                <label class="control-label">Text d'Affichage du Slogan</label>
                                                <input id="txt_pub" runat="server" type="text" data-parsley-trigger="change" placeholder="Text d'Affichage" autocomplete="off" class="form-control">
                                            </div>
                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:Image ID="img_publicite" runat="server" Style="width: 400px; height: 150px;" />

                                        </asp:TableCell>
                                    </asp:TableRow>
                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <label class="control-label">Video de Présentation </label>
                                            <asp:FileUpload ID="filevideo" runat="server" />
                                        </asp:TableCell>

                                        <asp:TableCell>
                                            <video style="width: 400px; height: 150px;" runat="server" id="videopresentation" controls>
                                                <source runat="server" id="videopresen" type="video/mp4" />
                                            </video>

                                        </asp:TableCell>
                                    </asp:TableRow>

                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <button type="submit" class="btn btn-success" runat="server" id="btnenreg" onserverclick="btnenreg_ServerClick">Mettre à Jour les Informations</button>

                                        </asp:TableCell>
                                    </asp:TableRow>
                                </asp:Table>

                            </div>
                        </div>
                        <div id="step2" runat="server" visible="false">
                            <h2 class="StepTitle">Rubrique 2</h2>
                            <div class="table-responsive">
                                <asp:Table runat="server">



                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <label class="control-label">Historique</label>
                                            <textarea id="txt_contexte" runat="server" class="textarea_editor form-control border-radius-0" cols="100" rows="20"></textarea>
                                            <asp:FileUpload ID="filecontext" runat="server" />

                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:Image ID="img_context" runat="server" Style="width: 400px; height: 150px;" />

                                        </asp:TableCell>
                                    </asp:TableRow>
                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <label class="control-label">A Propos de REFEADES</label>
                                            <textarea id="txt_intervention" runat="server" class="textarea_editor form-control border-radius-0" rows="20"></textarea>
                                            <asp:FileUpload ID="fileintervention" runat="server" />

                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:Image ID="img_intervention" runat="server" Style="width: 400px; height: 150px;" />

                                        </asp:TableCell>
                                    </asp:TableRow>
                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <label class="control-label">Vision</label>
                                            <textarea id="txt_vision" runat="server" class="form-control" rows="20"></textarea>
                                            <asp:FileUpload ID="filevision" runat="server" />

                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:Image ID="img_vision" runat="server" Style="width: 400px; height: 150px;" />

                                        </asp:TableCell>
                                    </asp:TableRow>


                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <button type="submit" class="btn btn-success" runat="server" id="btnpercent" onserverclick="btnpercent_ServerClick">Mettre à Jour les Informations</button>

                                        </asp:TableCell>
                                    </asp:TableRow>
                                </asp:Table>

                                <div class="form-group">
                                </div>
                            </div>

                        </div>


                        <div id="step3" runat="server" visible="false">
                            <h2 class="StepTitle">Rubrique 3.</h2>
                            <div class="form-group">
                                <label for="middle-name" class="control-label">Logo de l' Institution</label>

                                <asp:FileUpload ID="filelogo" runat="server" />
                                <asp:Image ID="logo" runat="server" Style="width: 400px; height: 150px;" />

                            </div>
                            <div class="form-group">
                                <label class="control-label">
                                    Nom de l'Institution <span class="required">*</span>
                                </label>
                                <input type="text" id="txtnm" runat="server" class="form-control">
                            </div>


                            <div class="form-group">
                                <label class="control-label">Boîte Postale(BP)</label>

                                <input class="form-control" type="text" runat="server" id="txtbp">
                            </div>

                            <div class="form-group">
                                <label class="control-label">
                                    Email de l'Institution <span class="required">*</span>
                                </label>

                                <input class="form-control" type="email" runat="server" id="txtemail">
                            </div>

                            <div class="form-group">
                                <label class="control-label">Mot de Passe de E-mail du Institution (Assurez vous que le mot de passe soit le vrai mot de passe)</label>

                                <input class="form-control" type="password" runat="server" id="txtpswd">
                            </div>


                            <div class="form-group">
                                <label class="control-label">
                                    Adresse Complète <span class="required">*</span>
                                </label>

                                <input class="form-control" type="text" runat="server" id="txtadress">
                            </div>

                            <div class="form-group">
                                <label class="control-label">
                                    N° Telephone <span class="required">*</span>
                                </label>

                                <input class="form-control" type="text" runat="server" id="txttel">
                            </div>
                             <div class="form-group">
                                <label class="control-label">
                                    D'autres Coordonnées de Contact (Si vous avez d'autres contacts que les visiteurs peuvent utiliser pour trouver) <span class="required">*</span>
                                </label>

                                 <textarea id="txtcoordonne" runat="server" class="textarea_editor form-control border-radius-0" cols="100" rows="20"></textarea>
                                  
                            </div>


                            <div class="form-group">
                                <label class="control-label">Site Web</label>

                                <input class="form-control" type="text" runat="server" id="txtWebSite">
                            </div>
                            <div class="form-group">
                                <label class="control-label">ID Facebook</label>

                                <input class="form-control" type="text" runat="server" id="txtfacebook">
                            </div>

                            <div class="form-group">
                                <label class="control-label">ID Whatsapp</label>

                                <input class="form-control" type="text" runat="server" id="txtwhsp">
                            </div>

                            <div class="form-group">
                                <label class="control-label">ID Istagramm</label>

                                <input class="form-control" type="text" runat="server" id="txtistagrm">
                            </div>

                            <div class="form-group">
                                <label class="control-label">ID Twitter</label>

                                <input class="form-control" type="text" runat="server" id="txttwitter">
                            </div>
                            <div class="form-group">
                                <label class="control-label">ID LinkedIn</label>

                                <input class="form-control" type="text" runat="server" id="txtlinkedin">
                            </div>
                            <div class="form-group">
                                <label class="control-label">ID YouTube</label>

                                <input class="form-control" type="text" runat="server" id="txtyoutube">
                            </div>

                            <div class="form-group">
                                <button type="submit" class="btn btn-success" runat="server" id="btnrs" onserverclick="btnrs_ServerClick">Mettre à Jour les Informations</button>
                            </div>


                            <div class="col-md-4 mb-md-5">
                            </div>
                        </div>

                         <div id="step4" runat="server" visible="false">
                            <h2 class="StepTitle">Rubrique 4.</h2>
                           
                            <div class="form-group">
                                <label class="control-label">
                                    Titre de l'Hymne National <span class="required">*</span>
                                </label>
                                <input type="text" id="txttitrehymnenational" runat="server" class="form-control">
                            </div>


                            <div class="form-group">
                                <label class="control-label">Fichier Audio de l'Hymne national</label>
                                 <asp:FileUpload ID="fileaudiohymne" runat="server" />
                            </div>

                            <div class="form-group">
                                <label class="control-label">
                                    Fichier Pdf de l'Hymne national (.mp3) <span class="required">*</span>
                                </label>
                                 <asp:FileUpload ID="filepdfhymne" runat="server" />
                            </div>

                         
                            <div class="form-group">
                                <label class="control-label">
                                    Text de l'Hymne National <span class="required">*</span>
                                </label>
                                  <textarea id="txthymnenational" runat="server" class="textarea_editor form-control border-radius-0" cols="100" rows="20"></textarea>
                                          
                            </div>


                            <div class="form-group">
                                <button type="submit" class="btn btn-success" runat="server" id="btnenreghymne" onserverclick="btnenreghymne_ServerClick">Mettre à Jour les Informations</button>
                            </div>


                            <div class="col-md-4 mb-md-5">
                            </div>
                        </div>
                    </div>


                </div>
            </div>
        </section>
    </div>
</asp:Content>
