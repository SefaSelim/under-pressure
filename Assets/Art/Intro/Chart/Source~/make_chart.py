"""Render the intro plate from public-domain Natural Earth shapefiles.
Pass a folder containing the downloaded zip files, then the destination PNG.
Sources: https://naturalearth.s3.amazonaws.com/50m_physical/ne_50m_land.zip
and https://naturalearth.s3.amazonaws.com/10m_physical/ne_10m_bathymetry_{K_200,J_1000,H_3000,F_5000}.zip.
"""
import sys, math
from pathlib import Path
import shapefile
from PIL import Image,ImageDraw,ImageFont
import numpy as np
root=Path(sys.argv[1]);w,h=4096,2048
im=Image.new('RGB',(w,h),(9,26,26));dr=ImageDraw.Draw(im)
def xy(lon,lat):return ((lon+82)/134*w,(82-lat)/54*h)
def paths(filename):
    with shapefile.Reader(str(root/(filename+'.zip'))) as shp:
        for shape in shp.iterShapes():
            xmin,ymin,xmax,ymax=shape.bbox
            if xmax< -82 or xmin>52 or ymax<28 or ymin>82:continue
            ids=list(shape.parts)+[len(shape.points)]
            for i,j in zip(ids,ids[1:]):
                yield [xy(x,y) for x,y in shape.points[i:j]]
for name,tint,edge in [('K_200',(13,36,35),(31,61,55)),('J_1000',(13,33,34),(25,55,51)),('H_3000',(12,30,32),(23,49,46)),('F_5000',(9,24,26),(23,46,43))]:
    for line in paths('ne_10m_bathymetry_'+name):
        dr.polygon(line,fill=tint);dr.line(line,fill=edge,width=2)
for line in paths('ne_50m_land'):
    dr.polygon(line,fill=(34,54,44));dr.line(line,fill=(86,111,88),width=3)
font=ImageFont.truetype('consola.ttf',30);small=ImageFont.truetype('consola.ttf',22)
for lon in range(-80,51,10):
    x,_=xy(lon,82);dr.line((x,0,x,h),fill=(37,62,53),width=2)
    if -78<lon<50:dr.text((x+8,14),str(abs(lon))+'°'+('W' if lon<0 else 'E' if lon>0 else ''),font=small,fill=(87,111,91))
for lat in range(30,81,10):
    _,y=xy(-82,lat);dr.line((0,y,w,y),fill=(37,62,53),width=2);dr.text((8,y+4),str(lat)+'°N',font=small,fill=(87,111,91))
for lon,lat,name in [(-42,74,'G R E E N L A N D'),(-19,65,'ICELAND'),(-63,55,'LABRADOR'),(-35,36,'N O R T H   A T L A N T I C'),(8,74,'NORWEGIAN SEA'),(-2,54,'BRITAIN')]:
    dr.text(xy(lon,lat),name,font=font,fill=(78,100,81),anchor='mm')
im=im.resize((2048,1024),Image.Resampling.LANCZOS)
a=np.asarray(im).astype(float);rng=np.random.default_rng(417);noise=rng.normal(0,1.08,(1024,2048))+np.cos(np.arange(1024)[:,None]*np.pi)*.65
Image.fromarray(np.uint8((a+noise[:,:,None]).clip(0,255))).save(sys.argv[2])
