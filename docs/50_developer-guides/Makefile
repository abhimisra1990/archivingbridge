targetDir:=../../../target/developer_guides

all: asciidoc pdf html

cleanAll: cleanHtml cleanPdf
	######## CLEAN DEVELOPER GUIDES ########
	rm -rf $(targetDir)

cleanHtml:
	######## CLEAN HTML ######## 
	rm -rf $(targetDir)/html

html: cleanHtml
	######## BUILD HTML ########
	mkdir -p $(targetDir)/html/_images
	find .. -wholename '*/_images/*.*' -exec cp -v '{}' '$(targetDir)/html/_images' ';'
	asciidoctor developer_guides.adoc \
		-a MODULE_NAME='$(MODULE_NAME)' \
		-a MODULE_VERSION='$(MODULE_VERSION)' \
		-a COPYRIGHT_YEAR='$(COPYRIGHT_YEAR)' \
		-b html5 -d book -o $(targetDir)/html/developer_guides.html

asciidoc: 
	echo TODO

cleanPdf:
	######## CLEAN PDF ######## 
	rm -rf $(targetDir)/pdf

pdf: cleanPdf
	######## BUILD PDF ######## 
	mkdir -p $(targetDir)/pdf/workspace
	# copy all src files to pdf workspace 
	cp -r .. $(targetDir)/pdf/workspace
	# copy images to central folder within pdf workspace
	mkdir -p $(targetDir)/pdf/workspace/50_developer-guides/_images
	find .. -wholename '*/_images/*.*' -exec cp -v '{}' '$(targetDir)/pdf/workspace/50_developer-guides/_images' ';'
	# create PDF
	asciidoctor-pdf \
		-a pdf-theme=$(targetDir)/pdf/workspace/.asciidoc-config/themes/pdf.yml \
		-a pdf-fontsdir=$(targetDir)/pdf/workspace/.asciidoc-config/fonts \
		-a MODULE_NAME='$(MODULE_NAME)' \
		-a MODULE_VERSION='$(MODULE_VERSION)' \
		-a COPYRIGHT_YEAR='$(COPYRIGHT_YEAR)' \
		-o $(targetDir)/pdf/developer_guides.pdf \
		$(targetDir)/pdf/workspace/50_developer-guides/developer_guides.adoc
	# remove pdf/workspace
	rm -rf $(targetDir)/pdf/workspace
