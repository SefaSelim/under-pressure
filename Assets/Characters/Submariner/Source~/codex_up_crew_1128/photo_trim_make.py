"""Extract local paint panels for the respirator, hood and boots from the crew turnaround."""
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
import sys
root=Path(__file__).parent
ref=Image.open(sys.argv[1]).convert("RGB")
out=Image.new("RGBA",(768,256))
def region(slot,box,outline,holes,color,exposure):
    src=ref.crop(box)
    mask=Image.new("L",src.size,0)
    draw=ImageDraw.Draw(mask)
    def loc(coords):return [(x-box[0],y-box[1]) for x,y in coords]
    draw.polygon(loc(outline),fill=255)
    for shape,points in holes:
        if shape=="oval":draw.ellipse(loc(points),fill=0)
        else:draw.polygon(loc(points),fill=0)
    mask=mask.filter(ImageFilter.GaussianBlur(1.6))
    samples=np.asarray(src,dtype=float)
    # Retain the worn local values, gently compressing the photographed highlights.
    sampled=(samples*.89+np.array(color)[None,None,:]*.11)*exposure
    tile=Image.fromarray(np.uint8(sampled.clip(0,255)),'RGB').convert("RGBA")
    tile.putalpha(mask);out.paste(tile.resize((256,256),Image.Resampling.LANCZOS),(256*slot,0))
region(0,(377,98,544,329),[(392,154),(402,135),(423,114),(447,107),(468,105),(492,112),(516,136),(530,170),(537,218),(533,265),(540,294),(529,310),(508,318),(495,314),(466,324),(430,321),(403,311),(389,283),(390,241),(387,202)],[],[106,98,73],.88)
region(1,(377,98,544,329),[(404,174),(421,158),(447,152),(470,150),(493,155),(509,170),(517,195),(516,216),(505,243),(491,263),(484,275),(441,276),(430,263),(415,245),(403,218),(398,196)],[
 ("oval",[(400,167),(455,225)]),("oval",[(469,167),(525,225)]),("poly",[(433,269),(445,261),(475,260),(489,269),(487,279),(431,279)])],[135,125,99],.86)
region(2,(296,982,414,1158),[(321,986),(398,986),(398,1023),(395,1059),(393,1098),(394,1122),(381,1144),(366,1151),(307,1148),(303,1130),(309,1106),(320,1086),(323,1058),(321,1034)],[],[48,44,36],.88)
# Remove the exposed face from the hood projection. A soft border lets the seam stay geometric.
hood=out.crop((0,0,256,256));a=hood.getchannel('A')
q=Image.new('L',(167,231),255);dr=ImageDraw.Draw(q)
face=[(459,148),(475,150),(493,156),(510,168),(521,188),(524,211),(518,241),(501,270),(484,289),(480,313),(447,315),(440,289),(422,274),(402,245),(394,217),(393,191),(400,176),(414,162),(435,153)]
dr.polygon([(x-377,y-98) for x,y in face],fill=0)
a=np.asarray(a,dtype=float)*np.asarray(q.filter(ImageFilter.GaussianBlur(2)).resize((256,256)))/255
hood.putalpha(Image.fromarray(a.astype('uint8')));out.paste(hood,(0,0))
out.save(root/'RespiratorPanels.png')
